
namespace Domain.Models
{
    public class Booking :BaseEntity
    {

        public enum BookingStatus
        {
            Active = 1,
            Cancelled = 2
        }

        public string  CustomerName { get; set; } = string.Empty;
        public int SeatCount { get; set; } 
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice => UnitPrice * SeatCount;

        public BookingStatus Status { get; set; } = BookingStatus.Active;
        public Tour Tour { get; set; } = null!;

        public int TourId { get; set; }


    }
}
