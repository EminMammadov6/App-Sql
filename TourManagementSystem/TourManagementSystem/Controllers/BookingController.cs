using Domain.Models;
using Service.Helpers.Constants;
using Service.Helpers.Enums;
using Service.Helpers.Exceptions;
using Service.Services.IServices;
using TourManagementSystem.Helpers;
using static Domain.Models.Booking;

namespace TourManagementSystem.Controllers
{
    internal class BookingController
    {
        private readonly IBookingService _bookingService;

        public BookingController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        public void Run()
        {
            while (true)
            {
                try
                {
                    ShowMenu();

                    int choice = ConsoleHelper.ReadSectionChoice(
                        (int)BookingMenu.GetAll, (int)BookingMenu.Back);

                    switch ((BookingMenu)choice)
                    {
                        case BookingMenu.Create:
                            Create();
                            break;

                        case BookingMenu.GetAll:
                            GetAll();
                            break;

                        case BookingMenu.GetById:
                            GetById();
                            break;

                        case BookingMenu.Update:
                            Update();
                            break;

                        case BookingMenu.Delete:
                            Delete();
                            break;

                        case BookingMenu.GetBookingsByTour:
                            GetBookingsByTour();
                            break;

                        case BookingMenu.SearchBookings:
                            SearchBookings();
                            break;

                        case BookingMenu.FilterBookings:
                            FilterBookings();
                            break;

                        case BookingMenu.CancelBooking:
                            CancelBooking();
                            break;

                        case BookingMenu.Back:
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
            Console.WriteLine("=== Rezervasiyalar ===");
            Console.WriteLine("1. Yeni rezervasiya yarat");
            Console.WriteLine("2. Bütün rezervasiyaları göstər");
            Console.WriteLine("3. Rezervasiyanı ID ilə tap");
            Console.WriteLine("4. Rezervasiyanı yenilə");
            Console.WriteLine("5. Rezervasiyanı sil");
            Console.WriteLine("6. Tura görə rezervasiyaları göstər");
            Console.WriteLine("7. Müştəri adına görə axtar");
            Console.WriteLine("8. Rezervasiyaları filtrlə");
            Console.WriteLine("9. Rezervasiyanı ləğv et");
            Console.WriteLine("0 və ya X. Əsas menyuya qayıt");
            Console.WriteLine("Əməliyyat zamanı menyuya qayıtmaq üçün X yazıb Enter basın.");
        }

        private int? CheckTour(int tourId, Booking? existingBooking = null)
        {
            int? seats = _bookingService.GetBookableSeats(tourId, existingBooking);

            if (seats <= 0)
            {
                throw new ValidationException("Bu turda boş yer yoxdur. Başqa tur seçin.");
            }

            if (seats.HasValue)
            {
                Console.WriteLine($"Mümkün yer sayı: {seats.Value}");
            }

            return seats;
        }

        private Booking ReadBooking()
        {
            var selection = ConsoleHelper.ReadById("Turun ID-si",
                id => (TourId: id, Seats: CheckTour(id)));

            return new Booking
            {
                TourId = selection.TourId,
                CustomerName = ConsoleHelper.ReadRequiredString(
                    "Müştərinin adı və soyadı: ", ExceptionMessages.CustomerNameRequired),
                SeatCount = ReadSeatCount(selection.Seats)
            };
        }

        private int? ReadOptionalTourId(Booking current)
        {
            while (true)
            {
                int? tourId = ConsoleHelper.ReadOptionalInt("Turun ID-si (0 - Geri): ");
                if (tourId == 0)
                {
                    throw new OperationCanceledException();
                }

                try
                {
                    CheckTour(tourId ?? current.TourId, current);
                    return tourId;
                }
                catch (Exception ex) when (ex is ValidationException or NotFoundException)
                {
                    ConsoleHelper.WriteError(ex.Message);
                }
            }
        }

        private int ReadSeatCount(int? availableSeats = null)
        {
            return ConsoleHelper.ReadValidated(
                () => ConsoleHelper.ReadPositiveInt("Yer sayı: ", ExceptionMessages.InvalidSeatCount),
                seatCount =>
                {
                    if (availableSeats.HasValue && seatCount > availableSeats.Value)
                    {
                        throw new ValidationException(
                            $"{ExceptionMessages.NotEnoughSeats} Boş yerlərin sayı: {availableSeats.Value}");
                    }
                });
        }

        private void SaveNewBooking(Booking booking)
        {
            while (true)
            {
                try
                {
                    _bookingService.Create(booking);
                    return;
                }
                catch (ValidationException ex) when (ex.Message == ExceptionMessages.NotEnoughSeats)
                {
                    ConsoleHelper.WriteError(ex.Message);
                    booking.SeatCount = ReadSeatCount();
                }
            }
        }

        private void PrintBooking(Booking booking)
        {
            Console.WriteLine(
                $"ID: {booking.Id} | Tur ID: {booking.TourId}");

            Console.WriteLine(
                $"Müştəri: {booking.CustomerName} | " +
                $"Yer sayı: {booking.SeatCount}");

            Console.WriteLine(
                $"Bir yerin qiyməti: {booking.UnitPrice:F2} AZN | " +
                $"Rezervasiya məbləği: {booking.TotalPrice:F2} AZN");

            Console.WriteLine(
                $"Status: {booking.Status} | " +
                $"Yaradılma tarixi: {booking.CreatedAt:dd.MM.yyyy HH:mm}");

            Console.WriteLine();
        }

        private void PrintBookings(List<Booking> bookings)
        {
            if (bookings.Count == 0)
            {
                Console.WriteLine("Rezervasiya tapılmadı.");
                return;
            }

            foreach (Booking booking in bookings)
            {
                PrintBooking(booking);
            }

            decimal total = bookings
                .Where(b => b.Status == BookingStatus.Active)
                .Sum(b => b.TotalPrice);

            Console.WriteLine($"Aktiv rezervasiyaların ümumi məbləği: {total:F2} AZN");
        }

        private void Create()
        {
            Booking booking = ReadBooking();

            SaveNewBooking(booking);

            ConsoleHelper.WriteSuccess(
                "Rezervasiya uğurla yaradıldı.");

            Console.WriteLine(
                $"{booking.SeatCount} yer × {booking.UnitPrice:F2} AZN = {booking.TotalPrice:F2} AZN");
            decimal total = _bookingService.GetTourTotal(booking.TourId);
            Console.WriteLine($"Tur üzrə aktiv rezervasiyaların ümumi məbləği: {total:F2} AZN");
        }

        private void GetAll()
        {
            List<Booking> bookings = _bookingService.GetAll();

            PrintBookings(bookings);
        }

        private void GetById()
        {
            List<Booking> bookings = ConsoleHelper.ReadById(
                "Rezervasiyanın ID-si",
                id => new List<Booking> { _bookingService.GetById(id) },
                _bookingService.GetAll);

            PrintBookings(bookings);
        }

        private void Update()
        {
            Booking existingBooking = ConsoleHelper.ReadById(
                "Yenilənəcək rezervasiyanın ID-si", _bookingService.GetById);

            Console.WriteLine("Hazırkı məlumatlar:");

            PrintBooking(existingBooking);

            Console.WriteLine("Saxlamaq istədiyiniz sahələri Enter ilə keçin.");

            int? tourId = ReadOptionalTourId(existingBooking);
            string customerName = ConsoleHelper.ReadString("Müştərinin adı və soyadı: ");

            while (true)
            {
                int? seatCount = ConsoleHelper.ReadOptionalInt("Yer sayı: ");

                try
                {
                    bool changed = _bookingService.UpdateFields(
                        existingBooking.Id, tourId, customerName, seatCount);

                    if (changed)
                    {
                        ConsoleHelper.WriteSuccess("Rezervasiya uğurla yeniləndi.");
                    }
                    else
                    {
                        Console.WriteLine("Heç nə dəyişilmədi.");
                    }
                    return;
                }
                catch (ValidationException ex) when (ex.Message == ExceptionMessages.InvalidSeatCount ||
                                                     ex.Message == ExceptionMessages.NotEnoughSeats)
                {
                    ConsoleHelper.WriteError(ex.Message);

                    if (ex.Message == ExceptionMessages.NotEnoughSeats)
                    {
                        int targetId = tourId ?? existingBooking.TourId;
                        if (_bookingService.GetBookableSeats(targetId, existingBooking) <= 0)
                        {
                            tourId = ReadOptionalTourId(existingBooking);
                        }
                    }
                }
            }
        }

        private void Delete()
        {
            Booking booking = ConsoleHelper.ReadById(
                "Silinəcək rezervasiyanın ID-si", _bookingService.GetById);

            PrintBooking(booking);

            string answer = ConsoleHelper.ReadString(
                "Silməyi təsdiqləmək üçün 1 daxil edin: ");

            if (answer.Trim() != "1")
            {
                Console.WriteLine("Silmə əməliyyatı ləğv edildi.");
                return;
            }

            _bookingService.Delete(booking.Id);

            ConsoleHelper.WriteSuccess(
                "Rezervasiya uğurla silindi.");
        }

        private void GetBookingsByTour()
        {
            List<Booking> bookings = ConsoleHelper.ReadById(
                "Turun ID-si", _bookingService.GetBookingsByTour, _bookingService.GetAll);

            PrintBookings(bookings);
        }

        private void SearchBookings()
        {
            string customerName = ConsoleHelper.ReadString(
                "Müştərinin adı (Enter - Hamısı): ");

            List<Booking> bookings = _bookingService
                .SearchBookings(customerName);

            PrintBookings(bookings);
        }

        private BookingStatus? ReadBookingStatus()
        {
            while (true)
            {
                Console.WriteLine("0. Bütün statuslar");
                Console.WriteLine("1. Active");
                Console.WriteLine("2. Cancelled");

                int choice = ConsoleHelper.ReadOptionalInt(
                    "Status seçin (Enter - Hamısı): ") ?? 0;

                switch (choice)
                {
                    case 0:
                        return null;

                    case 1:
                        return BookingStatus.Active;

                    case 2:
                        return BookingStatus.Cancelled;

                    default:
                        ConsoleHelper.WriteError(
                            "Yalnız 0, 1 və ya 2 daxil edin.");
                        break;
                }
            }
        }

        private void FilterBookings()
        {
            BookingStatus? status = ReadBookingStatus();

            Console.WriteLine(
                "İstifadə etmədiyiniz tarixləri Enter ilə keçin.");

            DateTime? startDate = ConsoleHelper.ReadOptionalDate(
                "Başlanğıc tarix (dd.MM.yyyy): ");

            DateTime? endDate = ConsoleHelper.ReadEndDate(
                "Son tarix (dd.MM.yyyy): ", startDate);

            Console.WriteLine("Yaradılma tarixinə görə sıralama:");

            bool isAscending = ConsoleHelper.ReadSortDirection();

            List<Booking> bookings = _bookingService.FilterBookings(
                status,
                startDate,
                endDate,
                isAscending);

            PrintBookings(bookings);
        }

        private void CancelBooking()
        {
            Booking booking = ConsoleHelper.ReadById(
                "Ləğv ediləcək rezervasiyanın ID-si", _bookingService.GetById);

            PrintBooking(booking);

            if (booking.Status == BookingStatus.Cancelled)
            {
                ConsoleHelper.WriteError(
                    "Rezervasiya artıq ləğv edilib.");
                return;
            }

            string answer = ConsoleHelper.ReadString(
                "Ləğv etməyi təsdiqləmək üçün 1 daxil edin: ");

            if (answer.Trim() != "1")
            {
                Console.WriteLine("Əməliyyat dayandırıldı.");
                return;
            }

            _bookingService.CancelBooking(booking.Id);

            ConsoleHelper.WriteSuccess(
                "Rezervasiya uğurla ləğv edildi.");
        }
    }
}