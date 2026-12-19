using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using System.Globalization;
using System.Text;

namespace TourManagementSystem.Helpers
{
    public static class ConsoleHelper
    {
        public static string ReadString(string message)
        {
            Console.Write(message);

            string? input = Console.ReadLine();

            if (input == null)
            {
                throw new EndOfStreamException();
            }

            CheckForCancel(input);
            return input;
        }

        private static void CheckForCancel(string input)
        {
            if (input.Trim().Equals("x", StringComparison.OrdinalIgnoreCase))
            {
                throw new OperationCanceledException();
            }
        }

        public static int ReadSectionChoice(int showAll, int back)
        {
            try
            {
                return ReadOptionalInt("Seçiminiz (Enter - Hamısı): ") ?? showAll;
            }
            catch (OperationCanceledException)
            {
                return back;
            }
        }

        public static T ReadValidated<T>(Func<T> read, Action<T> validate)
        {
            while (true)
            {
                T value = read();

                try
                {
                    validate(value);
                    return value;
                }
                catch (ValidationException ex)
                {
                    WriteError(ex.Message);
                }
            }
        }

        public static string ReadRequiredString(string message, string errorMessage)
        {
            return ReadValidated(() => ReadString(message), value =>
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ValidationException(errorMessage);
                }
            });
        }

        public static int ReadPositiveInt(string message, string errorMessage)
        {
            return ReadValidated(() => ReadInt(message), value =>
            {
                if (value <= 0)
                {
                    throw new ValidationException(errorMessage);
                }
            });
        }

        public static T ReadById<T>(string label, Func<int, T> find, Func<T>? getAll = null)
        {
            while (true)
            {
                int? input = getAll == null
                    ? ReadInt($"{label} (0 - Geri): ")
                    : ReadOptionalInt($"{label} (Enter - Hamısı, 0 - Geri): ");

                if (!input.HasValue && getAll != null)
                {
                    return getAll();
                }

                int id = input.GetValueOrDefault();

                if (id == 0)
                {
                    throw new OperationCanceledException();
                }

                try
                {
                    return find(id);
                }
                catch (Exception ex) when (ex is ValidationException or NotFoundException)
                {
                    WriteError(ex.Message);
                }
            }
        }

        public static int ReadInt(string message)
        {
            while (true)
            {
                int? value = ReadOptionalInt(message);
                if (value.HasValue)
                {
                    return value.Value;
                }

                WriteError("Düzgün tam ədəd daxil edin.");
            }
        }

        public static int? ReadOptionalInt(string message)
        {
            while (true)
            {
                string input = ReadString(message);

                if (string.IsNullOrWhiteSpace(input))
                {
                    return null;
                }

                if (int.TryParse(input, out int result))
                {
                    return result;
                }

                WriteError("Düzgün tam ədəd daxil edin.");
            }
        }

        public static decimal ReadDecimal(string message)
        {
            while (true)
            {
                string input = ReadString(message).Trim();

                input = input.Replace(',', '.');

                if (decimal.TryParse(
                    input,
                    CultureInfo.InvariantCulture,
                    out decimal result))
                {
                    return result;
                }

                WriteError("Düzgün məbləğ daxil edin.");
            }
        }

        public static DateTime ReadDate(string message)
        {
            while (true)
            {
                string input = ReadString(message).Trim();

                if (DateTime.TryParseExact(
                    input,
                    "dd.MM.yyyy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime result))
                {
                    return result;
                }

                WriteError("Tarixi dd.MM.yyyy formatında daxil edin.");
            }
        }

        public static decimal? ReadOptionalDecimal(string message)
        {
            while (true)
            {
                string input = ReadString(message).Trim();

                if (string.IsNullOrWhiteSpace(input))
                {
                    return null;
                }

                input = input.Replace(',', '.');

                if (decimal.TryParse(
                    input,
                    CultureInfo.InvariantCulture,
                    out decimal result))
                {
                    return result;
                }

                WriteError("Düzgün məbləğ daxil edin.");
            }
        }

        public static DateTime? ReadOptionalDate(string message)
        {
            while (true)
            {
                string input = ReadString(message).Trim();

                if (string.IsNullOrWhiteSpace(input))
                {
                    return null;
                }

                if (DateTime.TryParseExact(
                    input,
                    "dd.MM.yyyy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime result))
                {
                    return result;
                }

                WriteError("Tarixi dd.MM.yyyy formatında daxil edin.");
            }
        }

        public static DateTime? ReadEndDate(string message, DateTime? startDate)
        {
            return ReadValidated(() => ReadOptionalDate(message), endDate =>
            {
                if (startDate.HasValue && endDate.HasValue &&
                    startDate.Value.Date > endDate.Value.Date)
                {
                    throw new ValidationException(ExceptionMessages.InvalidDateRange);
                }
            });
        }

        public static string ReadPassword(string message)
        {
            if (Console.IsInputRedirected)
            {
                return ReadString(message);
            }

            Console.Write(message);

            StringBuilder password = new StringBuilder();

            while (true)
            {
                var key = Console.ReadKey(true);

                if (key.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    break;
                }

                if (key.Key == ConsoleKey.Backspace)
                {
                    if (password.Length > 0)
                    {
                        password.Length--;
                        Console.Write("\b \b");
                    }
                }
                else if (!char.IsControl(key.KeyChar))
                {
                    password.Append(key.KeyChar);
                    Console.Write("*");
                }
            }

            string input = password.ToString();
            CheckForCancel(input);
            return input;
        }

        public static bool ReadSortDirection()
        {
            while (true)
            {
                Console.WriteLine("1. ASC - Artan sıra");
                Console.WriteLine("2. DESC - Azalan sıra");

                int choice = ReadOptionalInt("Seçiminiz (Enter - Artan sıra): ") ?? 1;

                if (choice == 1)
                {
                    return true;
                }

                if (choice == 2)
                {
                    return false;
                }

                WriteError("Yalnız 1 və ya 2 daxil edin.");
            }
        }

        public static void WriteSuccess(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;

            Console.WriteLine(message);

            Console.ResetColor();
        }

        public static void WriteError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;

            Console.WriteLine(message);

            Console.ResetColor();
        }

        public static void Pause()
        {
            Console.WriteLine();

            Console.Write("Davam etmək üçün düyməyə basın...");

            Console.ReadKey(true);
        }
    }
}