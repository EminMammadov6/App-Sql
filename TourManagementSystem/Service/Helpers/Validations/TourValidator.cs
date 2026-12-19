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

            ValidatePrice(tour.Price);

            if (tour.Capacity <= 0)
            {
                throw new ValidationException(
                    ExceptionMessages.InvalidCapacity);
            }
        }

        public static void ValidateNewTourStartDate(DateTime startDate)
        {
            if (startDate.Date < DateTime.Today)
            {
                throw new ValidationException(ExceptionMessages.PastTourStartDate);
            }
        }

        public static void ValidatePrice(decimal price)
        {
            if (price <= 0 || !IsPriceInRange(price))
            {
                throw new ValidationException(ExceptionMessages.InvalidPrice);
            }
        }

        public static void ValidateFilterPrice(decimal? price)
        {
            if (price.HasValue && !IsPriceInRange(price.Value))
            {
                throw new ValidationException(ExceptionMessages.InvalidFilterPrice);
            }
        }

        private static bool IsPriceInRange(decimal price)
        {
            return price >= 0 && price <= 99999999.99m &&
                decimal.Round(price, 2) == price;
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

            ValidateFilterPrice(minPrice);
            ValidateMaxPrice(maxPrice, minPrice);
        }

        public static void ValidateMaxPrice(decimal? maxPrice, decimal? minPrice)
        {
            ValidateFilterPrice(maxPrice);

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