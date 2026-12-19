using Repository.Data;
using Domain.Models;
using Repository.Repositories.IRepositories;
using static Domain.Models.Booking;

namespace Repository.Repositories
{
    public class TourRepository : BaseRepository<Tour>, ITourRepository
    {
        public TourRepository(AppDbContext context) : base(context)
        {
        }

        public List<Tour> FilterTours(string? destination,
            DateTime? startDate, DateTime? endDate, decimal? minPrice,
            decimal? maxPrice, bool isAscending)
        {
            IQueryable<Tour> query = _dbSet;
            if(!string.IsNullOrEmpty(destination))
            {
                query = query.Where(t => t.Destination == destination);
            }
            if (startDate.HasValue) 
            {               
                query = query.Where(t => t.StartDate >= startDate.Value);
            }
            if (endDate.HasValue)
            {
                query = query.Where(t => t.StartDate.Date <= endDate.Value.Date);
            }
            if (minPrice.HasValue)
            {
                query = query.Where(t => t.Price >= minPrice.Value);
            }
            if (maxPrice.HasValue)
            {
                query = query.Where(t => t.Price <= maxPrice.Value);
            }
            if (isAscending)
            {
                query = query.OrderBy(t => t.Price);
            }
            else
            {
                query = query.OrderByDescending(t => t.Price);
            }
            return query.ToList();

        }

        public int? GetAvailableSeats(int tourId)
        {
            return _dbSet
                .Where(t => t.Id == tourId)
                .Select(t => (int?)(t.Capacity -
                    (t.Bookings
                        .Where(b => b.Status == BookingStatus.Active)
                        .Sum(b => (int?)b.SeatCount) ?? 0)))
                .FirstOrDefault();
        }

      
            public List<(string Name, int TotalBookedSeats)> GetMostBookedTours(int topCount)
        {
            return _dbSet
                .Select(t => new
                {
                    Name = t.Name,
                    TotalBookedSeats = t.Bookings
                        .Where(b => b.Status == BookingStatus.Active)
                        .Sum(b => (int?)b.SeatCount) ?? 0
                })
                .OrderByDescending(m => m.TotalBookedSeats)
                .Take(topCount)
                .AsEnumerable()
                .Select(m => (m.Name, m.TotalBookedSeats))
                .ToList();
        }
        

        public List<Tour> SearchTours(string keyword)
        {
            return _dbSet
                .Where(m => m.Name.Contains(keyword) ||
            m.Destination.Contains(keyword)).ToList();
        }
    }
}
