using Domain.Models;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;

namespace Service.Helpers.Validations
{
    public static class TourValidator
    {
        public static void Validate(Tour tour)
        {
            if (string.IsNullOrWhiteSpace(tour.Name))
            {
                throw new ValidationException(
                    ExceptionMessages.TourNameRequired);
            }

            if (string.IsNullOrWhiteSpace(tour.Destination))
            {
                throw new ValidationException(
                    ExceptionMessages.DestinationRequired);
            }

            if (tour.Price <= 0)
            {
                if (tour.Price <= 0 ||
      tour.Price > 99999999.99m ||
      decimal.Round(tour.Price, 2) != tour.Price)
                {
                    throw new ValidationException(
                        ExceptionMessages.InvalidPrice);
                }
            }

            if (tour.Capacity <= 0)
            {
                throw new ValidationException(
                    ExceptionMessages.InvalidCapacity);
            }
        }

        public static void ValidateFilter(
            DateTime? startDate,
            DateTime? endDate,
            decimal? minPrice,
            decimal? maxPrice)
        {
            if (startDate.HasValue && endDate.HasValue &&
                startDate.Value.Date > endDate.Value.Date)
            {
                throw new ValidationException(
                    ExceptionMessages.InvalidDateRange);
            }

            if (minPrice.HasValue && maxPrice.HasValue &&
                minPrice.Value > maxPrice.Value)
            {
                throw new ValidationException(
                    ExceptionMessages.InvalidPriceRange);
            }
        }

        public static void ValidateId(int id)
        {
            if (id <= 0)
            {
                throw new ValidationException(
                    ExceptionMessages.InvalidId);
            }
        }

        public static void ValidateTopCount(int topCount)
        {
            if (topCount <= 0)
            {
                throw new ValidationException(
                    ExceptionMessages.InvalidTopCount);
            }
        }
    }
}