
using Domain.Models;
using Service.Helpers.Constants;
using Service.Helpers.Enums;
using Service.Helpers.Exceptions;
using Service.Helpers.Validations;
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
                            User? user = Login();
                            if (user != null)
                            {
                                return user;
                            }
                            break;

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
                catch (OperationCanceledException)
                {
                    ConsoleHelper.WriteError("Əməliyyat ləğv edildi.");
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
            Console.WriteLine("Menyuya qayıtmaq üçün X yazıb Enter basın.");

            string fullName = ConsoleHelper.ReadValidated(
                () => ConsoleHelper.ReadString("Ad və soyad: "),
                UserValidator.ValidateFullName);

            string email = ReadRegistrationEmail();

            string password = ConsoleHelper.ReadValidated(
                () => ConsoleHelper.ReadPassword("Şifrə: "),
                UserValidator.ValidatePassword);

            string confirmPassword = ConsoleHelper.ReadValidated(
                () => ConsoleHelper.ReadPassword("Şifrəni təkrar daxil edin: "),
                value => UserValidator.ValidateConfirmPassword(password, value));

            while (true)
            {
                try
                {
                    _authService.Register(fullName, email, password, confirmPassword);
                    break;
                }
                catch (ValidationException ex) when (ex.Message == ExceptionMessages.EmailAlreadyExists)
                {
                    ConsoleHelper.WriteError(ex.Message);
                    email = ReadRegistrationEmail();
                }
            }

            ConsoleHelper.WriteSuccess(
                "Qeydiyyat tamamlandı. İndi sistemə daxil ola bilərsiniz.");
        }

        private string ReadRegistrationEmail()
        {
            return ConsoleHelper.ReadValidated(
                () => ConsoleHelper.ReadString("E-poçt: "),
                _authService.CheckEmail);
        }

        private User? Login()
        {
            Console.WriteLine();
            Console.WriteLine("=== Giriş ===");
            Console.WriteLine("Menyuya qayıtmaq üçün X yazıb Enter basın.");

            while (true)
            {
                string email = ConsoleHelper.ReadValidated(
                    () => ConsoleHelper.ReadString("E-poçt (0 - Geri): "), value =>
                    {
                        if (value.Trim() != "0")
                        {
                            UserValidator.ValidateEmail(value);
                        }
                    });

                if (email.Trim() == "0")
                {
                    return null;
                }

                string password = ConsoleHelper.ReadValidated(
                    () => ConsoleHelper.ReadPassword("Şifrə: "), value =>
                    {
                        if (string.IsNullOrWhiteSpace(value))
                        {
                            throw new ValidationException(ExceptionMessages.InvalidCredentials);
                        }
                    });

                try
                {
                    User user = _authService.Login(email, password);
                    ConsoleHelper.WriteSuccess($"Xoş gəldiniz, {user.FullName}!");
                    return user;
                }
                catch (ValidationException ex)
                {
                    ConsoleHelper.WriteError(ex.Message);
                }
            }
        }
    }
}