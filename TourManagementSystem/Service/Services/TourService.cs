

using Domain.Models;
using Repository.Repositories.IRepositories;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using Service.Helpers.Validations;
using Service.Services.IServices;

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
            TourValidator.ValidateNewTourStartDate(tour.StartDate);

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

        public decimal GetCurrentPrice(int tourId)
        {
            TourValidator.ValidateId(tourId);
            return _tourRepository.GetCurrentPrice(tourId)
                ?? throw new NotFoundException(ExceptionMessages.TourNotFound);
        }

        public Dictionary<int, decimal> GetBookingTotals(int[] tourIds)
        {
            return _tourRepository.GetBookingTotals(tourIds);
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
                return GetAll();
            }

            return _tourRepository.SearchTours(keyword.Trim());
        }

        public void Update(Tour tour)
        {
            Tour existingTour = GetForUpdate(tour.Id);
            SaveUpdate(existingTour, tour, trimText: true);
        }

        public bool UpdateFields(int id, string? name, string? destination,
            DateTime? startDate, decimal? price, int? capacity)
        {
            Tour current = GetForUpdate(id);
            Tour updated = new Tour
            {
                Id = id,
                Name = string.IsNullOrWhiteSpace(name) ? current.Name : name.Trim(),
                Destination = string.IsNullOrWhiteSpace(destination) ? current.Destination : destination.Trim(),
                StartDate = startDate ?? current.StartDate,
                Price = price ?? current.Price,
                Capacity = capacity ?? current.Capacity
            };

            if (updated.Name == current.Name &&
                updated.Destination == current.Destination &&
                updated.StartDate == current.StartDate &&
                updated.Price == current.Price &&
                updated.Capacity == current.Capacity)
            {
                return false;
            }

            SaveUpdate(current, updated, trimText: false);
            return true;
        }

        private Tour GetForUpdate(int id)
        {
            TourValidator.ValidateId(id);
            return _tourRepository.GetForUpdate(id)
                ?? throw new NotFoundException(ExceptionMessages.TourNotFound);
        }

        private void SaveUpdate(Tour existingTour, Tour tour, bool trimText)
        {
            TourValidator.Validate(tour);

            int bookedSeats = _tourRepository
                .GetBookedSeats(tour.Id);

            if (tour.Capacity < bookedSeats)
            {
                throw new ValidationException(
                    ExceptionMessages.CapacityExceeded);
            }

            existingTour.Name = trimText ? tour.Name.Trim() : tour.Name;
            existingTour.Destination = trimText ? tour.Destination.Trim() : tour.Destination;
            existingTour.Price = tour.Price;
            existingTour.Capacity = tour.Capacity;
            existingTour.StartDate = tour.StartDate;

            _tourRepository.Update(existingTour);
        }
    }
}
