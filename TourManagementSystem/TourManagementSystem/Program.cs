using Domain.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Repository.Data;
using Repository.Repositories;
using Repository.Repositories.IRepositories;
using Service.Helpers.Constants;
using Service.Services;
using Service.Services.IServices;
using System.Data.Common;
using System.Text;
using TourManagementSystem.Controllers;
using TourManagementSystem.Helpers;

namespace TourManagementSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            try
            {
                using AppDbContext context = new AppDbContext();

                if (!context.Database.CanConnect())
                {
                    ConsoleHelper.WriteError(
                        ExceptionMessages.DatabaseConnectionError);

                    return;
                }

                IUserRepository userRepository =
                    new UserRepository(context);

                ITourRepository tourRepository =
                    new TourRepository(context);

                IBookingRepository bookingRepository =
                    new BookingRepository(context);

                IPasswordHasher<User> passwordHasher =
                    new PasswordHasher<User>();

                IAuthService authService = new AuthService(
                    userRepository,
                    passwordHasher);

                ITourService tourService = new TourService(
                    tourRepository);

                IBookingService bookingService = new BookingService(
                    bookingRepository,
                    tourService);

                AuthController authController = new AuthController(
                    authService);

                TourController tourController = new TourController(
                    tourService);

                BookingController bookingController =
                    new BookingController(bookingService);

                MainController mainController = new MainController(
                    authController,
                    tourController,
                    bookingController);

                mainController.Run();
            }
            catch (DbUpdateException)
            {
                ConsoleHelper.WriteError(
                    ExceptionMessages.DatabaseUpdateError);
            }
            catch (DbException)
            {
                ConsoleHelper.WriteError(
                    ExceptionMessages.DatabaseOperationError);
            }
            catch (PlatformNotSupportedException)
            {
                ConsoleHelper.WriteError(
                    ExceptionMessages.DatabaseConnectionError);
            }
        }
    }
}