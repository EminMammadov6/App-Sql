using Domain.Models;
using Microsoft.AspNetCore.Identity;
using Repository.Data;
using Repository.Repositories;
using Repository.Repositories.IRepositories;
using Service.Services;
using Service.Services.IServices;
using System.Text;
using TourManagementSystem.Controllers;

namespace TourManagementSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            using AppDbContext context = new AppDbContext();

            IUserRepository userRepository = new UserRepository(context);

            ITourRepository tourRepository = new TourRepository(context);

            IBookingRepository bookingRepository = new BookingRepository(context);

            IPasswordHasher<User> passwordHasher = new PasswordHasher<User>();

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

            BookingController bookingController = new BookingController(
                bookingService);

            MainController mainController = new MainController(
                authController,
                tourController,
                bookingController);

            mainController.Run();
        }
    }
}