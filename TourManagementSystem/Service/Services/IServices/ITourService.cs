

using Domain.Models;

namespace Service.Services.IServices
{
    public interface ITourService
    {
        void Create(Tour tour);
        List<Tour> GetAll();
        Tour GetById(int id);
        void Update(Tour tour); 
        void Delete(int id);

        List<Tour> SearchTours(string keyword);
        List<Tour> FilterTours(
            string? destination,
            DateTime? startDate, 
            DateTime? endDate, 
            decimal? minPrice, 
            decimal? maxPrice,
            bool isAscending);

        int GetAvailableSeats(int tourId);

        List<(string Name, int TotalBookedSeats)> 
            GetMostBookedTours(int topCount);

    }
}
