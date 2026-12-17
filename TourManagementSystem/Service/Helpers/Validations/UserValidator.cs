
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using System.Net.Mail;
using System.Text.RegularExpressions;

namespace Service.Helpers.Validations
{
    public static class UserValidator
    {
        private static void ValidateFullName(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
            {
                throw new ValidationException(
                    ExceptionMessages.FullNameRequired);
            }

            fullName = fullName.Trim();

            string pattern =
                @"^\p{L}+(?:['’-]\p{L}+)*(?: +\p{L}+(?:['’-]\p{L}+)*)+$";

            if (!Regex.IsMatch(fullName, pattern))
            {
                throw new ValidationException(
                    ExceptionMessages.InvalidFullName);
            }

        }
        private static void ValidateEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                throw new ValidationException(
                    ExceptionMessages.EmailRequired);
            }

            email = email.Trim();

            if (email.Length > 254 ||
                !MailAddress.TryCreate(email, out var address) ||
                address.Address != email ||
                !address.Host.Contains('.') ||
                address.Host.StartsWith('.') ||
                address.Host.EndsWith('.'))
            {
                throw new ValidationException(
                    ExceptionMessages.InvalidEmail);
            }
        }
        private static void ValidatePassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
            {
                throw new ValidationException(
                    ExceptionMessages.PasswordRequired);
            }

            if (password.Length < 8 ||
                !password.Any(char.IsUpper) ||
                !password.Any(char.IsLower) ||
                !password.Any(char.IsDigit) ||
                !password.Any(c => char.IsPunctuation(c) || char.IsSymbol(c)))
            {
                throw new ValidationException(
                    ExceptionMessages.WeakPassword);
            }
        }
        private static void ValidateConfirmPassword(
    string password,
    string confirmPassword)
        {
            if (string.IsNullOrWhiteSpace(confirmPassword))
            {
                throw new ValidationException(
                    ExceptionMessages.ConfirmPasswordRequired);
            }

            if (password != confirmPassword)
            {
                throw new ValidationException(
                    ExceptionMessages.PasswordMismatch);
            }
        }
        public static void ValidateRegister(
             string fullName,
             string email,
             string password,
             string confirmPassword)
        {
            ValidateFullName(fullName);
            ValidateEmail(email);
            ValidatePassword(password);
            ValidateConfirmPassword(password, confirmPassword);
        }
        public static void ValidateLogin(
                string email,
                string password)
        {
            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                throw new ValidationException(
                    ExceptionMessages.InvalidCredentials);
            }
        }

    }
}