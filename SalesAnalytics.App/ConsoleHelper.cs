using System;
using System.Globalization;
using System.Net.Mail;

namespace SalesAnalytics.App;

/// <summary>
/// Safe console input helpers (requirement R1 + general validation).
/// Every helper loops until a valid value is entered; none of them throw on
/// bad input, so the menu can recover from "abc" without crashing.
/// </summary>
internal static class ConsoleHelper
{
    // For menus: keeps asking until the number is in range
    public static int ReadIntInRange(string prompt, int min, int max)
    {
        while (true)
        {
            int value = ReadInt(prompt);
            if (value >= min && value <= max)
                return value;
            Console.WriteLine($"  Please enter a number between {min} and {max}.");
        }
    }

    // For date filters (e.g. sales between two dates)
    public static DateTime ReadDate(string prompt)
    {
        while (true)
        {
            string input = ReadRequiredString($"{prompt} (yyyy-MM-dd): ");
            if (DateTime.TryParseExact(input, "yyyy-MM-dd",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime result))
                return result;
            Console.WriteLine("  Invalid date. Example: 2026-03-18");
        }
    }
    public static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("  A value is required. Please try again.");
                continue;
            }
            if (int.TryParse(input.Trim(), out int result))
                return result;
            Console.WriteLine($"  '{input}' is not a valid integer. Please try again.");
        }
    }

    public static int ReadIntOrDefault(string prompt, int defaultValue)
    {
        Console.Write(prompt);
        Console.Write($" (default {defaultValue}): ");
        string? input = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(input))
            return defaultValue;
        if (int.TryParse(input.Trim(), out int result))
            return result;
        Console.WriteLine($"  '{input}' is not a valid integer. Keeping current value.");
        return defaultValue;
    }

// ...inside ConsoleHelper

public static string ReadEmail(string prompt)
{
    while (true)
    {
        string input = ReadRequiredString(prompt);
        if (IsValidEmail(input))
            return input;
        Console.WriteLine("  Invalid email. Example: name@example.com");
    }
}

public static bool IsValidEmail(string email)
{
    if (!MailAddress.TryCreate(email, out MailAddress? parsed))
        return false;

    // Reject forms like "Sara <sara@example.com>" and domains without a dot
    return parsed.Address == email && parsed.Host.Contains('.');
}

public static decimal ReadDecimal(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("  A value is required. Please try again.");
                continue;
            }
            if (decimal.TryParse(input.Trim(), out decimal result))
                return result;
            Console.WriteLine($"  '{input}' is not a valid decimal number. Please try again.");
        }
    }

    /// <summary>
    /// Reads a decimal that must be strictly greater than zero. Used for
    /// Job salary (validation requirement: invalid salary).
    /// </summary>
    public static decimal ReadPositiveDecimal(string prompt)
    {
        while (true)
        {
            decimal value = ReadDecimal(prompt);
            if (value > 0)
                return value;
            Console.WriteLine("  Value must be greater than zero. Please try again.");
        }
    }

    /// <summary>
    /// Reads an int that must be greater than or equal to zero. Used for
    /// Years of experience (validation requirement: negative years of
    /// experience).
    /// </summary>
    public static int ReadNonNegativeInt(string prompt)
    {
        while (true)
        {
            int value = ReadInt(prompt);
            if (value >= 0)
                return value;
            Console.WriteLine("  Value cannot be negative. Please try again.");
        }
    }

    /// <summary>
    /// Reads an int that must be strictly greater than zero. Used for Id
    /// prompts in update/remove flows (validation requirement: negative Ids).
    /// </summary>
    public static int ReadPositiveInt(string prompt)
    {
        while (true)
        {
            int value = ReadInt(prompt);
            if (value > 0)
                return value;
            Console.WriteLine("  Id must be a positive integer. Please try again.");
        }
    }

    public static decimal ReadDecimalOrDefault(string prompt, decimal defaultValue)
    {
        Console.Write(prompt);
        Console.Write($" (default {defaultValue}): ");
        string? input = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(input))
            return defaultValue;
        if (decimal.TryParse(input.Trim(), out decimal result))
            return result;
        Console.WriteLine($"  '{input}' is not a valid decimal. Keeping current value.");
        return defaultValue;
    }

    public static string ReadString(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine() ?? string.Empty;
    }

    public static string ReadRequiredString(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input))
                return input.Trim();
            Console.WriteLine("  This field is required. Please try again.");
        }
    }

    public static string ReadStringOrDefault(string prompt, string defaultValue)
    {
        Console.Write(prompt);
        Console.Write($" (default {defaultValue}): ");
        string? input = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(input))
            return defaultValue;
        return input.Trim();
    }



  
}
