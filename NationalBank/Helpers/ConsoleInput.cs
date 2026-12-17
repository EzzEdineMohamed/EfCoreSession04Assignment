using System.Globalization;
using System.Net.Mail;

namespace NationalBank.Helpers;

// Every Read method keeps asking until the input is valid,
// so wrong input (letters instead of numbers, bad dates, ...) never crashes the app.
public static class ConsoleInput
{
    private const int LabelWidth = 15;

    public static string ReadRequired(string label, int maxLength)
    {
        while (true)
        {
            Prompt(label);
            string input = (Console.ReadLine() ?? string.Empty).Trim();

            if (input.Length == 0)
                ConsoleUi.Error($"{label} is required.");
            else if (input.Length > maxLength)
                ConsoleUi.Error($"{label} can't be longer than {maxLength} characters.");
            else
                return input;
        }
    }

    public static int ReadInt(string label, int min = int.MinValue, int max = int.MaxValue)
    {
        while (true)
        {
            Prompt(label);
            string input = (Console.ReadLine() ?? string.Empty).Trim();

            if (!int.TryParse(input, out int value))
                ConsoleUi.Error("Please enter a valid whole number.");
            else if (value < min || value > max)
                ConsoleUi.Error($"Please enter a number between {min} and {max}.");
            else
                return value;
        }
    }

    public static string ReadNationalId(string label)
    {
        while (true)
        {
            Prompt(label);
            string input = (Console.ReadLine() ?? string.Empty).Trim();

            if (input.Length is < 10 or > 14 || !input.All(char.IsDigit))
                ConsoleUi.Error("National ID must be 10 to 14 digits (numbers only).");
            else
                return input;
        }
    }

    public static DateTime ReadDateOfBirth(string label)
    {
        while (true)
        {
            Prompt(label);
            Console.Write("(yyyy-MM-dd) ");
            string input = (Console.ReadLine() ?? string.Empty).Trim();

            if (!DateTime.TryParseExact(input, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                                        DateTimeStyles.None, out DateTime date))
                ConsoleUi.Error("Invalid date. Use the format yyyy-MM-dd, e.g. 2000-01-25.");
            else if (date > DateTime.Today)
                ConsoleUi.Error("Date of birth can't be in the future.");
            else if (date.Year < 1900)
                ConsoleUi.Error("Please enter a realistic date (year 1900 or later).");
            else
                return date;
        }
    }

    public static string ReadEmail(string label)
    {
        while (true)
        {
            Prompt(label);
            string input = (Console.ReadLine() ?? string.Empty).Trim();

            if (input.Length == 0 || input.Length > 150 || !IsValidEmail(input))
                ConsoleUi.Error("Please enter a valid email address, e.g. name@mail.com.");
            else
                return input;
        }
    }

    public static string ReadPhone(string label)
    {
        while (true)
        {
            Prompt(label);
            string input = (Console.ReadLine() ?? string.Empty).Trim();

            string digits = input.StartsWith('+') ? input[1..] : input;
            if (digits.Length is < 7 or > 15 || !digits.All(char.IsDigit))
                ConsoleUi.Error("Phone must be 7 to 15 digits (an optional leading + is allowed).");
            else
                return input;
        }
    }

    // Prints a numbered list and returns the chosen option
    public static T ReadChoice<T>(string title, params T[] options)
    {
        Console.WriteLine($"{title}:");
        for (int i = 0; i < options.Length; i++)
            Console.WriteLine($"    {i + 1}) {options[i]}");

        while (true)
        {
            Console.Write("  Choice: ");
            string input = (Console.ReadLine() ?? string.Empty).Trim();

            if (int.TryParse(input, out int n) && n >= 1 && n <= options.Length)
                return options[n - 1];

            ConsoleUi.Error($"Please choose a number from 1 to {options.Length}.");
        }
    }

    private static void Prompt(string label) => Console.Write($"{label.PadRight(LabelWidth)}: ");

    private static bool IsValidEmail(string email)
    {
        try
        {
            var address = new MailAddress(email);
            return address.Address == email && email.Contains('.', StringComparison.Ordinal);
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
