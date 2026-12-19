using System;
using System.Globalization;
using System.IO;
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

            return input;
        }

        public static int ReadInt(string message)
        {
            while (true)
            {
                string input = ReadString(message);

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

        public static string ReadPassword(string message)
        {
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

            return password.ToString();
        }

        public static bool ReadSortDirection()
        {
            while (true)
            {
                Console.WriteLine("1. ASC - Artan sıra");
                Console.WriteLine("2. DESC - Azalan sıra");

                int choice = ReadInt("Seçiminizi daxil edin: ");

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