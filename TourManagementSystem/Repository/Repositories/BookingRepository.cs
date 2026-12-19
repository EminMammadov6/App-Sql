using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Repository.Data;
using Repository.Repositories.IRepositories;
using static Domain.Models.Booking;

namespace Repository.Repositories
{
    public class BookingRepository : BaseRepository<Booking>, IBookingRepository
    {
        public BookingRepository(AppDbContext context) : base(context)
        {
        }
        public List<Booking> GetBookingsByTour(int tourId)
        {
            return _dbSet
                .Where(b => b.TourId == tourId)
                .ToList();
        }
        public List<Booking> SearchBookings(string customerName)
        {
            return _dbSet.Where(b => b.CustomerName.Contains(customerName)).ToList();
        }
        public List<Booking> FilterBookings(
            BookingStatus? status,
            DateTime? startDate,
            DateTime? endDate,
            bool isAscending)
        {
            IQueryable<Booking> query = _dbSet;
            if (status.HasValue)
            {
                query = query.Where(b => b.Status == status.Value);
            }
            if (startDate.HasValue)
            {
                query = query.Where(b => b.CreatedAt >= startDate.Value.Date);
            }
            if (endDate.HasValue)
            {
                query = query.Where(b => b.CreatedAt.Date <= endDate.Value.Date);
            }
            if (isAscending)
            {
                query = query.OrderBy(b => b.SeatCount);
            }
            else
            {
                query = query.OrderByDescending(b => b.SeatCount);
            }
            return query.ToList();
        }
        public void CancelBooking(int bookingId)
        {
            var booking = GetById(bookingId);
            if (booking == null)
            {
                throw new KeyNotFoundException("Rezervasiya tapılmadı.");
            }
            if (booking.Status == BookingStatus.Cancelled)
            {
                return;
            }



            booking.Status = BookingStatus.Cancelled;

            Update(booking);

        }
        public Booking? GetForUpdate(int id)
        {
            var trackedBooking = _dbSet.Local
                .FirstOrDefault(b => b.Id == id);

            if (trackedBooking != null)
            {
                _dbSet.Entry(trackedBooking).State = EntityState.Detached;
            }

            return _dbSet.FirstOrDefault(b => b.Id == id);
        }

    }
}
