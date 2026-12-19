
using Domain.Models;
using Microsoft.AspNetCore.Identity;
using Repository.Repositories.IRepositories;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using Service.Helpers.Validations;
using Service.Services.IServices;

namespace Service.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher<User> _passwordHasher;


        public AuthService(
            IUserRepository userRepository,
                IPasswordHasher<User> passwordHasher)

        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
        }



        public void CheckEmail(string email)
        {
            UserValidator.ValidateEmail(email);
            EnsureEmailAvailable(email.Trim().ToLowerInvariant());
        }

        public User Login(string email, string password)
        {
            UserValidator.ValidateLogin(email, password);

            email = email.Trim().ToLowerInvariant();
            var user = _userRepository.GetByEmail(email);
            if (user == null)
            {
                throw new ValidationException(ExceptionMessages.InvalidCredentials);
            }
            var result = _passwordHasher.VerifyHashedPassword(user, 
                user.PasswordHash, password);

            if (result == PasswordVerificationResult.Failed)
                {
                throw new ValidationException(ExceptionMessages.InvalidCredentials);
            }
            if (result == PasswordVerificationResult.SuccessRehashNeeded)
            {
                user.PasswordHash = _passwordHasher.HashPassword(user, password);
                _userRepository.Update(user);
            }
            return user;
        }

        public void Register(string fullName,
            string email, string password, string confirmPassword)
        {
            UserValidator.ValidateRegister(fullName, email, password, confirmPassword);

            {
                fullName = fullName.Trim();
                email = email.Trim().ToLowerInvariant();

                EnsureEmailAvailable(email);

                User user = new User
                {
                    FullName = fullName.Trim(),
                    Email = email.Trim().ToLowerInvariant(),
                };

                user.PasswordHash = _passwordHasher.HashPassword(user, password);
                _userRepository.Create(user);
            }
        }

        private void EnsureEmailAvailable(string email)
        {
            if (_userRepository.GetByEmail(email) != null)
            {
                throw new ValidationException(ExceptionMessages.EmailAlreadyExists);
            }
        }
    }
}
