using Domain.Models;
using Service.Helpers.Constants;
using Service.Helpers.Enums;
using Service.Helpers.Exceptions;
using Service.Helpers.Validations;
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

                    int choice = ConsoleHelper.ReadSectionChoice(
                        (int)TourMenu.GetAll, (int)TourMenu.Back);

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
                catch (OperationCanceledException)
                {
                    ConsoleHelper.WriteError("Əməliyyat ləğv edildi.");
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
            Console.WriteLine("0 və ya X. Əsas menyuya qayıt");
            Console.WriteLine("Əməliyyat zamanı menyuya qayıtmaq üçün X yazıb Enter basın.");
        }

        private Tour ReadNewTour()
        {
            Tour tour = new Tour();

            tour.Name = ConsoleHelper.ReadRequiredString(
                "Turun adı: ", ExceptionMessages.TourNameRequired);

            tour.Destination = ConsoleHelper.ReadRequiredString(
                "İstiqamət: ", ExceptionMessages.DestinationRequired);

            tour.StartDate = ConsoleHelper.ReadValidated(
                () => ConsoleHelper.ReadDate("Başlama tarixi (dd.MM.yyyy): "),
                TourValidator.ValidateNewTourStartDate);

            tour.Price = ConsoleHelper.ReadValidated(
                () => ConsoleHelper.ReadDecimal("Qiymət (AZN): "),
                TourValidator.ValidatePrice);

            tour.Capacity = ConsoleHelper.ReadPositiveInt(
                "Ümumi yer sayı: ", ExceptionMessages.InvalidCapacity);

            return tour;
        }

        private int? ReadOptionalCapacity()
        {
            return ConsoleHelper.ReadValidated(
                () => ConsoleHelper.ReadOptionalInt("Ümumi yer sayı: "), capacity =>
                {
                    if (capacity <= 0)
                    {
                        throw new ValidationException(ExceptionMessages.InvalidCapacity);
                    }
                });
        }

        private void PrintTour(Tour tour, decimal? bookingTotal = null)
        {
            Console.WriteLine(
                $"ID: {tour.Id} | {tour.Name} | {tour.Destination}");

            Console.WriteLine(
                $"Tarix: {tour.StartDate:dd.MM.yyyy} | " +
                $"Qiymət: {tour.Price:F2} AZN | " +
                $"Tutum: {tour.Capacity}");

            if (bookingTotal.HasValue)
            {
                Console.WriteLine($"Aktiv rezervasiyaların ümumi məbləği: {bookingTotal.Value:F2} AZN");
            }

            Console.WriteLine();
        }

        private void PrintTours(List<Tour> tours)
        {
            if (tours.Count == 0)
            {
                Console.WriteLine("Tur tapılmadı.");
                return;
            }

            int[] tourIds = tours.Select(t => t.Id).ToArray();
            var totals = _tourService.GetBookingTotals(tourIds);

            foreach (Tour tour in tours)
            {
                PrintTour(tour, totals.GetValueOrDefault(tour.Id));
            }
        }

        private void Create()
        {
            Tour tour = ReadNewTour();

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
            List<Tour> tours = ConsoleHelper.ReadById(
                "Turun ID-si", id => new List<Tour> { _tourService.GetById(id) }, _tourService.GetAll);

            PrintTours(tours);
        }

        private void Update()
        {
            Tour existingTour = ConsoleHelper.ReadById(
                "Yenilənəcək turun ID-si", _tourService.GetById);

            Console.WriteLine("Hazırkı məlumatlar:");

            PrintTour(existingTour);

            Console.WriteLine("Saxlamaq istədiyiniz sahələri Enter ilə keçin.");

            string name = ConsoleHelper.ReadString("Turun adı: ");
            string destination = ConsoleHelper.ReadString("İstiqamət: ");
            DateTime? startDate = ConsoleHelper.ReadOptionalDate("Başlama tarixi (dd.MM.yyyy): ");
            decimal? price = ConsoleHelper.ReadValidated(
                () => ConsoleHelper.ReadOptionalDecimal("Qiymət (AZN): "), value =>
                {
                    if (value.HasValue)
                    {
                        TourValidator.ValidatePrice(value.Value);
                    }
                });
            int? capacity = ReadOptionalCapacity();

            while (true)
            {
                try
                {
                    bool changed = _tourService.UpdateFields(
                        existingTour.Id, name, destination, startDate, price, capacity);

                    if (changed)
                    {
                        ConsoleHelper.WriteSuccess("Tur yeniləndi.");
                    }
                    else
                    {
                        Console.WriteLine("Heç nə dəyişilmədi.");
                    }
                    return;
                }
                catch (ValidationException ex) when (ex.Message == ExceptionMessages.CapacityExceeded)
                {
                    ConsoleHelper.WriteError(ex.Message);
                    capacity = ReadOptionalCapacity();
                }
            }
        }

        private void Delete()
        {
            Tour tour = ConsoleHelper.ReadById(
                "Silinəcək turun ID-si", _tourService.GetById);

            PrintTour(tour);

            string answer = ConsoleHelper.ReadString(
                "Silməyi təsdiqləmək üçün 1 daxil edin: ");

            if (answer.Trim() != "1")
            {
                Console.WriteLine("Silmə əməliyyatı ləğv edildi.");
                return;
            }

            _tourService.Delete(tour.Id);

            ConsoleHelper.WriteSuccess("Tur silindi.");
        }

        private void SearchTours()
        {
            string keyword = ConsoleHelper.ReadString(
                "Turun adı və ya istiqaməti (Enter - Hamısı): ");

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

            DateTime? endDate = ConsoleHelper.ReadEndDate(
                "Son tarix (dd.MM.yyyy): ", startDate);

            decimal? minPrice = ConsoleHelper.ReadValidated(
                () => ConsoleHelper.ReadOptionalDecimal("Minimum qiymət: "),
                TourValidator.ValidateFilterPrice);

            decimal? maxPrice = ConsoleHelper.ReadValidated(
                () => ConsoleHelper.ReadOptionalDecimal("Maksimum qiymət: "),
                value => TourValidator.ValidateMaxPrice(value, minPrice));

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
            int availableSeats = ConsoleHelper.ReadById(
                "Turun ID-si", _tourService.GetAvailableSeats);

            Console.WriteLine(
                $"Boş yerlərin sayı: {availableSeats}");
        }

        private void GetMostBookedTours()
        {
            int topCount = ConsoleHelper.ReadValidated(
                () => ConsoleHelper.ReadOptionalInt("İlk neçə turu göstərək? (Enter - Hamısı): ")
                    ?? int.MaxValue,
                TourValidator.ValidateTopCount);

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