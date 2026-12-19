using Domain.Models;
using Service.Helpers.Enums;
using Service.Helpers.Exceptions;
using Service.Services.IServices;
using TourManagementSystem.Helpers;

namespace TourManagementSystem.Controllers
{
    internal class TourController
    {
        private readonly ITourService _tourService;

        public TourController(ITourService tourService)
        {
            _tourService = tourService;
        }

        public void Run()
        {
            while (true)
            {
                try
                {
                    ShowMenu();

                    int choice = ConsoleHelper.ReadInt("Seçiminiz: ");

                    switch ((TourMenu)choice)
                    {
                        case TourMenu.Create:
                            Create();
                            break;

                        case TourMenu.GetAll:
                            GetAll();
                            break;

                        case TourMenu.GetById:
                            GetById();
                            break;

                        case TourMenu.Update:
                            Update();
                            break;

                        case TourMenu.Delete:
                            Delete();
                            break;

                        case TourMenu.SearchTours:
                            SearchTours();
                            break;

                        case TourMenu.FilterTours:
                            FilterTours();
                            break;

                        case TourMenu.GetAvailableSeats:
                            GetAvailableSeats();
                            break;

                        case TourMenu.GetMostBookedTours:
                            GetMostBookedTours();
                            break;

                        case TourMenu.Back:
                            return;

                        default:
                            ConsoleHelper.WriteError(
                                "0-dan 9-a qədər rəqəm daxil edin.");
                            break;
                    }
                }
                catch (ValidationException ex)
                {
                    ConsoleHelper.WriteError(ex.Message);
                }
                catch (NotFoundException ex)
                {
                    ConsoleHelper.WriteError(ex.Message);
                }
                catch (EndOfStreamException)
                {
                    return;
                }
            }
        }

        private void ShowMenu()
        {
            Console.WriteLine();
            Console.WriteLine("=== Turlar ===");
            Console.WriteLine("1. Yeni tur yarat");
            Console.WriteLine("2. Bütün turları göstər");
            Console.WriteLine("3. Turu ID ilə tap");
            Console.WriteLine("4. Turu yenilə");
            Console.WriteLine("5. Turu sil");
            Console.WriteLine("6. Ada və ya istiqamətə görə axtar");
            Console.WriteLine("7. Turları filtrlə");
            Console.WriteLine("8. Boş yerlərin sayını göstər");
            Console.WriteLine("9. Ən çox yer bron edilmiş turları göstər");
            Console.WriteLine("0. Əsas menyuya qayıt");
        }

        private Tour ReadTour()
        {
            Tour tour = new Tour();

            tour.Name = ConsoleHelper.ReadString("Turun adı: ");

            tour.Destination = ConsoleHelper.ReadString("İstiqamət: ");

            tour.StartDate = ConsoleHelper.ReadDate(
                "Başlama tarixi (dd.MM.yyyy): ");

            tour.Price = ConsoleHelper.ReadDecimal("Qiymət (AZN): ");

            tour.Capacity = ConsoleHelper.ReadInt("Ümumi yer sayı: ");

            return tour;
        }

        private void PrintTour(Tour tour)
        {
            Console.WriteLine(
                $"ID: {tour.Id} | {tour.Name} | {tour.Destination}");

            Console.WriteLine(
                $"Tarix: {tour.StartDate:dd.MM.yyyy} | " +
                $"Qiymət: {tour.Price:F2} AZN | " +
                $"Tutum: {tour.Capacity}");

            Console.WriteLine();
        }

        private void PrintTours(List<Tour> tours)
        {
            if (tours.Count == 0)
            {
                Console.WriteLine("Tur tapılmadı.");
                return;
            }

            foreach (Tour tour in tours)
            {
                PrintTour(tour);
            }
        }

        private void Create()
        {
            Tour tour = ReadTour();

            _tourService.Create(tour);

            ConsoleHelper.WriteSuccess("Tur yaradıldı.");
        }

        private void GetAll()
        {
            List<Tour> tours = _tourService.GetAll();

            PrintTours(tours);
        }

        private void GetById()
        {
            int id = ConsoleHelper.ReadInt("Turun ID-si: ");

            Tour tour = _tourService.GetById(id);

            PrintTour(tour);
        }

        private void Update()
        {
            int id = ConsoleHelper.ReadInt(
                "Yenilənəcək turun ID-si: ");

            Tour existingTour = _tourService.GetById(id);

            Console.WriteLine("Hazırkı məlumatlar:");

            PrintTour(existingTour);

            Console.WriteLine("Bütün sahələri yenidən daxil edin.");

            Tour updatedTour = ReadTour();

            updatedTour.Id = id;

            _tourService.Update(updatedTour);

            ConsoleHelper.WriteSuccess("Tur yeniləndi.");
        }

        private void Delete()
        {
            int id = ConsoleHelper.ReadInt(
                "Silinəcək turun ID-si: ");

            Tour tour = _tourService.GetById(id);

            PrintTour(tour);

            string answer = ConsoleHelper.ReadString(
                "Silməyi təsdiqləmək üçün 1 daxil edin: ");

            if (answer.Trim() != "1")
            {
                Console.WriteLine("Silmə əməliyyatı ləğv edildi.");
                return;
            }

            _tourService.Delete(id);

            ConsoleHelper.WriteSuccess("Tur silindi.");
        }

        private void SearchTours()
        {
            string keyword = ConsoleHelper.ReadString(
                "Turun adı və ya istiqaməti: ");

            List<Tour> tours = _tourService.SearchTours(keyword);

            PrintTours(tours);
        }

        private void FilterTours()
        {
            Console.WriteLine(
                "İstifadə etmədiyiniz filtrləri Enter ilə keçin.");

            string destination = ConsoleHelper.ReadString(
                "İstiqamət: ");

            DateTime? startDate = ConsoleHelper.ReadOptionalDate(
                "İlk tarix (dd.MM.yyyy): ");

            DateTime? endDate = ConsoleHelper.ReadOptionalDate(
                "Son tarix (dd.MM.yyyy): ");

            decimal? minPrice = ConsoleHelper.ReadOptionalDecimal(
                "Minimum qiymət: ");

            decimal? maxPrice = ConsoleHelper.ReadOptionalDecimal(
                "Maksimum qiymət: ");

            Console.WriteLine("Qiymətə görə sıralama:");

            bool isAscending = ConsoleHelper.ReadSortDirection();

            List<Tour> tours = _tourService.FilterTours(
                destination,
                startDate,
                endDate,
                minPrice,
                maxPrice,
                isAscending);

            PrintTours(tours);
        }

        private void GetAvailableSeats()
        {
            int id = ConsoleHelper.ReadInt("Turun ID-si: ");

            int availableSeats = _tourService.GetAvailableSeats(id);

            Console.WriteLine(
                $"Boş yerlərin sayı: {availableSeats}");
        }

        private void GetMostBookedTours()
        {
            int topCount = ConsoleHelper.ReadInt(
                "İlk neçə turu göstərək? ");

            var tours = _tourService.GetMostBookedTours(topCount);

            if (tours.Count == 0)
            {
                Console.WriteLine("Tur tapılmadı.");
                return;
            }

            foreach (var tour in tours)
            {
                Console.WriteLine(
                    $"{tour.Name} | Bron edilmiş yer sayı: " +
                    $"{tour.TotalBookedSeats}");
            }
        }
    }
}