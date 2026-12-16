

using Domain.Models;
using Repository.Repositories.IRepositories;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using Service.Helpers.Validations;
using Service.Services.IServices;
using static Domain.Models.Booking;

namespace Service.Services
{
    public class TourService : ITourService
    {
        private readonly ITourRepository _tourRepository;
        public TourService(ITourRepository tourRepository)
        {
            _tourRepository = tourRepository;
        }
        public void Create(Tour tour)
        {
            TourValidator.Validate(tour);

            tour.Name = tour.Name.Trim();
            tour.Destination = tour.Destination.Trim();

            _tourRepository.Create(tour);
        }

        public void Delete(int id)
        {
            TourValidator.ValidateId(id);

            var tour = _tourRepository.GetById(id, nameof(Tour.Bookings));

            if (tour == null)
            {
                throw new NotFoundException(ExceptionMessages.TourNotFound);
            }

            if (tour.Bookings.Any())
            {
                throw new ValidationException(ExceptionMessages.TourHasBookings);
            }
            _tourRepository.Delete(tour);
        }

        public List<Tour> FilterTours(string? destination,
            DateTime? startDate,
            DateTime? endDate,
            decimal? minPrice,
            decimal? maxPrice,
            bool isAscending)
        {
            TourValidator.ValidateFilter(startDate, endDate, minPrice, maxPrice);

            return _tourRepository.FilterTours(
                destination?.Trim(),
                startDate?.Date,
                endDate?.Date,
                minPrice,
                maxPrice,
                isAscending);
        }

        public List<Tour> GetAll()
        {
            return _tourRepository.GetAll();
        }

        public int GetAvailableSeats(int tourId)
        {
            TourValidator.ValidateId(tourId);

            var availableSeats = _tourRepository.GetAvailableSeats(tourId);

            if (availableSeats == null)
            {
                throw new NotFoundException(ExceptionMessages.TourNotFound);
            }
            return availableSeats.Value;
        }

        public Tour GetById(int id)
        {
            TourValidator.ValidateId(id);
            var tour = _tourRepository.GetById(id);
            if (tour == null)
            {
                throw new NotFoundException(ExceptionMessages.TourNotFound);
            }
            return tour;
        }

        public List<(string Name, int TotalBookedSeats)> GetMostBookedTours(int topCount)
        {
            TourValidator.ValidateTopCount(topCount);

            return _tourRepository.GetMostBookedTours(topCount);
        }

        public List<Tour> SearchTours(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                throw new ValidationException(
                    ExceptionMessages.KeywordRequired);
            }

            return _tourRepository.SearchTours(keyword.Trim());
        }

        public void Update(Tour tour)
        {
            TourValidator.ValidateId(tour.Id);
            TourValidator.Validate(tour);

            var existingTour = _tourRepository.GetById(
              tour.Id, nameof(Tour.Bookings));

            if (existingTour == null)
            {
                throw new NotFoundException(ExceptionMessages.TourNotFound);

            }

            int bookedSeats = existingTour.Bookings
                .Where(b => b.Status == BookingStatus.Active)
                .Sum(b => b.SeatCount);

            if (tour.Capacity < bookedSeats)
            {
                throw new ValidationException(ExceptionMessages.CapacityExceeded);
            }

            existingTour.Name = tour.Name.Trim();
            existingTour.Destination = tour.Destination.Trim();
            existingTour.Price = tour.Price;
            existingTour.Capacity = tour.Capacity;
            existingTour.StartDate = tour.StartDate;

            _tourRepository.Update(existingTour);


        }
    }
}
