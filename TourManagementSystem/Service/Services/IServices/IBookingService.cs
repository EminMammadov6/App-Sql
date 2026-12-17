using Domain.Models;
using static Domain.Models.Booking;

namespace Service.Services.IServices
{
    public interface IBookingService
    {
        void Create(Booking booking);

        List<Booking> GetAll();

        Booking GetById(int id);

        void Update(Booking booking);

        void Delete(int id);

        List<Booking> GetBookingsByTour(int tourId);

        List<Booking> SearchBookings(string customerName);

        List<Booking> FilterBookings(
            BookingStatus? status,
            DateTime? startDate,
            DateTime? endDate,
            bool isAscending);

        void CancelBooking(int bookingId);
    }
}