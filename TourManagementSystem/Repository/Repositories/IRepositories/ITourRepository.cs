

using Domain.Models;

namespace Repository.Repositories.IRepositories
{
    public interface ITourRepository : IBaseRepository<Tour> 
    {   
        List<Tour> SearchTours(string keyword);

        List<Tour> FilterTours(
            string? destination,
            DateTime? startDate,
            DateTime? endDate,
            decimal? minPrice,
            decimal? maxPrice,
            bool isAscending);

        int? GetAvailableSeats(int tourId);

        List<(string Name, int TotalBookedSeats)> GetMostBookedTours(int topCount);

    }
}
