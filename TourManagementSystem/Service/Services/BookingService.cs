
using static Domain.Models.Booking;
using Domain.Models;
using Repository.Repositories.IRepositories;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using Service.Helpers.Validations;
using Service.Services.IServices;

namespace Service.Services
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository _bookingRepository;
        private readonly ITourService _tourService;
        public BookingService(IBookingRepository bookingRepository, ITourService tourService)
        {
            _bookingRepository = bookingRepository;
            _tourService = tourService;
        }
        public void CancelBooking(int bookingId)
        {
            var booking = GetById(bookingId);
            if (booking.Status ==BookingStatus.Cancelled)
            {
                return;
            }
            _bookingRepository.CancelBooking(bookingId);
        }

        public void Create(Booking booking)
        {
            BookingValidator.Validate(booking);
            var availableSeats = _tourService
                .GetAvailableSeats(booking.TourId);

            if (booking.SeatCount > availableSeats)
            {
                throw new ValidationException(
                    ExceptionMessages.NotEnoughSeats);
            }
            booking.CustomerName = booking.CustomerName.Trim();
            booking.Status =BookingStatus.Active;
            booking.CreatedAt = DateTime.Now;
            _bookingRepository.Create(booking);
        }

        public void Delete(int id)
        {
            var booking = GetById(id);
            _bookingRepository.Delete(booking);

        }

        public List<Booking> FilterBookings(
            BookingStatus? status,
            DateTime? startDate,
            DateTime? endDate,
            bool isAscending)
        {
            BookingValidator.ValidateFilter(status, startDate, endDate);
            return _bookingRepository.FilterBookings(
                status,
                startDate?.Date,
                endDate?.Date,
                isAscending);
        }

        public List<Booking> GetAll()
        {
            return _bookingRepository.GetAll(nameof(Booking.Tour));
        }

        public List<Booking> GetBookingsByTour(int tourId)
        {
            _tourService.GetById(tourId);

            return _bookingRepository.GetBookingsByTour(tourId);
        }

        public Booking GetById(int id)
        {
            BookingValidator.ValidateId(id);

            var booking = _bookingRepository.GetById(id, nameof(Booking.Tour));

            if (booking == null)
            {
                throw new NotFoundException(ExceptionMessages.BookingNotFound);
            }
            return booking;
        }

        public List<Booking> SearchBookings(string customerName)
        {
            if (string.IsNullOrWhiteSpace(customerName))
            {
                throw new ValidationException(
                    ExceptionMessages.CustomerNameRequired);
            }
            return _bookingRepository
                .SearchBookings(customerName.Trim());
        }

        public void Update(Booking booking)
        {
            BookingValidator.ValidateId(booking.Id);

            var existingBooking = _bookingRepository
                .GetForUpdate(booking.Id);

            if (existingBooking == null)
            {
                throw new NotFoundException(
                    ExceptionMessages.BookingNotFound);
            }

            BookingValidator.Validate(booking);

            int availableSeats = _tourService
                .GetAvailableSeats(booking.TourId);

            if (existingBooking.Status == BookingStatus.Active)
            {
                if (existingBooking.TourId == booking.TourId)
                {
                    availableSeats += existingBooking.SeatCount;
                }

                if (booking.SeatCount > availableSeats)
                {
                    throw new ValidationException(
                        ExceptionMessages.NotEnoughSeats);
                }
            }

            existingBooking.CustomerName = booking.CustomerName.Trim();
            existingBooking.SeatCount = booking.SeatCount;
            existingBooking.TourId = booking.TourId;

            _bookingRepository.Update(existingBooking);
        }
    }
}
