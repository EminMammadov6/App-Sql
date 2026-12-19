
using Domain.Models;
using Service.Helpers.Enums;
using Service.Helpers.Exceptions;
using Service.Services.IServices;
using TourManagementSystem.Helpers;

namespace TourManagementSystem.Controllers
{
    internal class AuthController
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        public User? Run()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine();
                    Console.WriteLine("=== İstifadəçi menyusu ===");
                    Console.WriteLine("1. Qeydiyyat");
                    Console.WriteLine("2. Giriş");
                    Console.WriteLine("0. Çıxış");

                    int choice = ConsoleHelper.ReadInt("Seçiminiz: ");

                    switch ((AuthMenu)choice)
                    {
                        case AuthMenu.Register:
                            Register();
                            break;

                        case AuthMenu.Login:
                            return Login();

                        case AuthMenu.Exit:
                            return null;

                        default:
                            ConsoleHelper.WriteError(
                                "Yalnız 0, 1 və ya 2 daxil edin.");
                            break;
                    }
                }
                catch (ValidationException ex)
                {
                    ConsoleHelper.WriteError(ex.Message);
                }
                catch (EndOfStreamException)
                {
                    return null;
                }
            }
        }

        private void Register()
        {
            Console.WriteLine();
            Console.WriteLine("=== Qeydiyyat ===");

            string fullName = ConsoleHelper.ReadString("Ad və soyad: ");
            string email = ConsoleHelper.ReadString("E-poçt: ");
            string password = ConsoleHelper.ReadPassword("Şifrə: ");

            string confirmPassword = ConsoleHelper.ReadPassword(
                "Şifrəni təkrar daxil edin: ");

            _authService.Register(
                fullName, email, password, confirmPassword);

            ConsoleHelper.WriteSuccess(
                "Qeydiyyat tamamlandı. İndi sistemə daxil ola bilərsiniz.");
        }

        private User Login()
        {
            Console.WriteLine();
            Console.WriteLine("=== Giriş ===");

            string email = ConsoleHelper.ReadString("E-poçt: ");
            string password = ConsoleHelper.ReadPassword("Şifrə: ");

            User user = _authService.Login(email, password);

            ConsoleHelper.WriteSuccess(
                $"Xoş gəldiniz, {user.FullName}!");

            return user;
        }
    }
}