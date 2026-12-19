using Domain.Models;

namespace Service.Services.IServices
{
    public interface IAuthService
    {
        void Register(
            string fullName,
            string email,
            string password,
            string confirmPassword);

        void CheckEmail(string email);

        User Login(string email, string password);
    }
}