

using Domain.Models;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using static Domain.Models.Booking;

namespace Service.Helpers.Validations
{
    public static class BookingValidator
    {
        public static void Validate(Booking booking)
        {
            ValidateId(booking.TourId);
            if (string.IsNullOrWhiteSpace(booking.CustomerName))
            {
                throw new ValidationException(
                    ExceptionMessages.CustomerNameRequired);
            }
            if(booking.SeatCount <= 0)
            {
                throw new ValidationException(
                    ExceptionMessages.InvalidSeatCount);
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
        public static void ValidateFilter(
            BookingStatus? status,
            DateTime? startDate,
            DateTime? endDate)
        {
            if (status.HasValue && !Enum.IsDefined(typeof(BookingStatus), status.Value))
            {
                throw new ValidationException(
                    ExceptionMessages.InvalidBookingStatus);

            }


            if (startDate.HasValue && endDate.HasValue &&
                startDate.Value.Date > endDate.Value.Date)
            {
                throw new ValidationException(
                    ExceptionMessages.InvalidDateRange);
            }
        }
    }
}