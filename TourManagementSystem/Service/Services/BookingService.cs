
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
            ValidateSeatAvailability(booking);

            booking.UnitPrice = _tourService.GetCurrentPrice(booking.TourId);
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

        public int? GetBookableSeats(int tourId, Booking? existingBooking = null)
        {
            int availableSeats = _tourService.GetAvailableSeats(tourId);

            if (existingBooking == null)
            {
                return availableSeats;
            }

            if (existingBooking.Status != BookingStatus.Active)
            {
                return null;
            }

            if (existingBooking.TourId == tourId)
            {
                availableSeats += existingBooking.SeatCount;
            }

            return availableSeats;
        }

        private void ValidateSeatAvailability(Booking booking, Booking? existingBooking = null)
        {
            int? availableSeats = GetBookableSeats(booking.TourId, existingBooking);

            if (availableSeats.HasValue && booking.SeatCount > availableSeats.Value)
            {
                throw new ValidationException(ExceptionMessages.NotEnoughSeats);
            }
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

        public decimal GetTourTotal(int tourId)
        {
            BookingValidator.ValidateId(tourId);
            var totals = _tourService.GetBookingTotals(new[] { tourId });

            if (!totals.TryGetValue(tourId, out decimal total))
            {
                throw new NotFoundException(ExceptionMessages.TourNotFound);
            }

            return total;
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
                return GetAll();
            }
            return _bookingRepository
                .SearchBookings(customerName.Trim());
        }

        public void Update(Booking booking)
        {
            Booking current = GetForUpdate(booking.Id);
            SaveUpdate(current, booking);
        }

        public bool UpdateFields(int id, int? tourId, string? customerName, int? seatCount)
        {
            Booking current = GetForUpdate(id);
            Booking updated = new Booking
            {
                Id = id,
                TourId = tourId ?? current.TourId,
                CustomerName = string.IsNullOrWhiteSpace(customerName)
                    ? current.CustomerName
                    : customerName.Trim(),
                SeatCount = seatCount ?? current.SeatCount
            };

            if (updated.TourId == current.TourId &&
                updated.CustomerName == current.CustomerName &&
                updated.SeatCount == current.SeatCount)
            {
                return false;
            }

            SaveUpdate(current, updated, trimName: false);
            return true;
        }

        private Booking GetForUpdate(int id)
        {
            BookingValidator.ValidateId(id);
            return _bookingRepository.GetForUpdate(id)
                ?? throw new NotFoundException(ExceptionMessages.BookingNotFound);
        }

        private void SaveUpdate(Booking existingBooking, Booking booking, bool trimName = true)
        {
            BookingValidator.Validate(booking);
            ValidateSeatAvailability(booking, existingBooking);

            if (existingBooking.TourId != booking.TourId)
            {
                existingBooking.UnitPrice = _tourService.GetCurrentPrice(booking.TourId);
            }

            existingBooking.CustomerName = trimName ? booking.CustomerName.Trim() : booking.CustomerName;
            existingBooking.SeatCount = booking.SeatCount;
            existingBooking.TourId = booking.TourId;

            _bookingRepository.Update(existingBooking);
        }
    }
}
