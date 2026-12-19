

using Domain.Models;

namespace Repository.Repositories.IRepositories
{
    public interface ITourRepository : IBaseRepository<Tour> 
    {
        Tour? GetForUpdate(int id);

        int GetBookedSeats(int tourId);
        List<Tour> SearchTours(string keyword);

        List<Tour> FilterTours(
            string? destination,
            DateTime? startDate,
            DateTime? endDate,
            decimal? minPrice,
            decimal? maxPrice,
            bool isAscending);

        int? GetAvailableSeats(int tourId);
        decimal? GetCurrentPrice(int tourId);
        Dictionary<int, decimal> GetBookingTotals(int[] tourIds);

        List<(string Name, int TotalBookedSeats)> GetMostBookedTours(int topCount);

    }
}
