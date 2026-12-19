using Domain.Models;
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

                    int choice = ConsoleHelper.ReadInt("Seçiminiz: ");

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
            Console.WriteLine("0. Əsas menyuya qayıt");
        }

        private Booking ReadBooking()
        {
            Booking booking = new Booking();

            booking.TourId = ConsoleHelper.ReadInt("Turun ID-si: ");

            booking.CustomerName = ConsoleHelper.ReadString(
                "Müştərinin adı və soyadı: ");

            booking.SeatCount = ConsoleHelper.ReadInt(
                "Yer sayı: ");

            return booking;
        }

        private void PrintBooking(Booking booking)
        {
            Console.WriteLine(
                $"ID: {booking.Id} | Tur ID: {booking.TourId}");

            Console.WriteLine(
                $"Müştəri: {booking.CustomerName} | " +
                $"Yer sayı: {booking.SeatCount}");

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
        }

        private void Create()
        {
            Booking booking = ReadBooking();

            _bookingService.Create(booking);

            ConsoleHelper.WriteSuccess(
                "Rezervasiya uğurla yaradıldı.");
        }

        private void GetAll()
        {
            List<Booking> bookings = _bookingService.GetAll();

            PrintBookings(bookings);
        }

        private void GetById()
        {
            int id = ConsoleHelper.ReadInt(
                "Rezervasiyanın ID-si: ");

            Booking booking = _bookingService.GetById(id);

            PrintBooking(booking);
        }

        private void Update()
        {
            int id = ConsoleHelper.ReadInt(
                "Yenilənəcək rezervasiyanın ID-si: ");

            Booking existingBooking = _bookingService.GetById(id);

            Console.WriteLine("Hazırkı məlumatlar:");

            PrintBooking(existingBooking);

            Console.WriteLine("Yeni məlumatları daxil edin.");

            Booking updatedBooking = ReadBooking();

            updatedBooking.Id = id;

            _bookingService.Update(updatedBooking);

            ConsoleHelper.WriteSuccess(
                "Rezervasiya uğurla yeniləndi.");
        }

        private void Delete()
        {
            int id = ConsoleHelper.ReadInt(
                "Silinəcək rezervasiyanın ID-si: ");

            Booking booking = _bookingService.GetById(id);

            PrintBooking(booking);

            string answer = ConsoleHelper.ReadString(
                "Silməyi təsdiqləmək üçün 1 daxil edin: ");

            if (answer.Trim() != "1")
            {
                Console.WriteLine("Silmə əməliyyatı ləğv edildi.");
                return;
            }

            _bookingService.Delete(id);

            ConsoleHelper.WriteSuccess(
                "Rezervasiya uğurla silindi.");
        }

        private void GetBookingsByTour()
        {
            int tourId = ConsoleHelper.ReadInt(
                "Turun ID-si: ");

            List<Booking> bookings = _bookingService
                .GetBookingsByTour(tourId);

            PrintBookings(bookings);
        }

        private void SearchBookings()
        {
            string customerName = ConsoleHelper.ReadString(
                "Müştərinin adı: ");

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

                int choice = ConsoleHelper.ReadInt(
                    "Status seçin: ");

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

            DateTime? endDate = ConsoleHelper.ReadOptionalDate(
                "Son tarix (dd.MM.yyyy): ");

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
            int id = ConsoleHelper.ReadInt(
                "Ləğv ediləcək rezervasiyanın ID-si: ");

            Booking booking = _bookingService.GetById(id);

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

            _bookingService.CancelBooking(id);

            ConsoleHelper.WriteSuccess(
                "Rezervasiya uğurla ləğv edildi.");
        }
    }
}