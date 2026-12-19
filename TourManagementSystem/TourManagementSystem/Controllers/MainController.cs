using Domain.Models;
using Service.Helpers.Enums;
using TourManagementSystem.Helpers;

namespace TourManagementSystem.Controllers
{
    internal class MainController
    {
        private readonly AuthController _authController;
        private readonly TourController _tourController;
        private readonly BookingController _bookingController;

        public MainController(
            AuthController authController,
            TourController tourController,
            BookingController bookingController)
        {
            _authController = authController;
            _tourController = tourController;
            _bookingController = bookingController;
        }

        public void Run()
        {
            while (true)
            {
                User? currentUser = _authController.Run();

                if (currentUser == null)
                {
                    return;
                }

                while (currentUser != null)
                {
                    try
                    {
                        ShowMenu(currentUser);

                        int choice = ConsoleHelper.ReadInt(
                            "Seçiminiz: ");

                        switch ((MainMenu)choice)
                        {
                            case MainMenu.Tours:
                                _tourController.Run();
                                break;

                            case MainMenu.Bookings:
                                _bookingController.Run();
                                break;

                            case MainMenu.Logout:
                                currentUser = null;

                                ConsoleHelper.WriteSuccess(
                                    "Hesabdan çıxış edildi.");
                                break;

                            case MainMenu.Exit:
                                ConsoleHelper.WriteSuccess(
                                    "Proqram bağlandı.");
                                return;

                            default:
                                ConsoleHelper.WriteError(
                                    "0-dan 3-ə qədər rəqəm daxil edin.");
                                break;
                        }
                    }
                    catch (OperationCanceledException)
                    {
                        continue;
                    }
                    catch (EndOfStreamException)
                    {
                        return;
                    }
                }
            }
        }

        private void ShowMenu(User currentUser)
        {
            Console.WriteLine();
            Console.WriteLine("=== Əsas menyu ===");
            Console.WriteLine($"İstifadəçi: {currentUser.FullName}");
            Console.WriteLine();
            Console.WriteLine("1. Turlar");
            Console.WriteLine("2. Rezervasiyalar");
            Console.WriteLine("3. Hesabdan çıxış");
            Console.WriteLine("0. Proqramdan çıxış");
        }
    }
}