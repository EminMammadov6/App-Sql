

using Domain.Models;
using static Domain.Models.Booking;

namespace Repository.Repositories.IRepositories
{
    public interface IBookingRepository : IBaseRepository<Booking>
    {
        List<Booking> GetBookingsByTour(int tourId);

        List<Booking> SearchBookings(string customerName);

        List<Booking> FilterBookings(
            BookingStatus? status,
            DateTime? startDate,
            DateTime? endDate,
            bool isAscending);

        void CancelBooking(int bookingId);

        Booking? GetForUpdate(int id);

    }
}
