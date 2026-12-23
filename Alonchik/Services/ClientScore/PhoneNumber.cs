namespace WebApplication1.Services.ClientScore;

public static class PhoneNumber
{
    // "050-123-4567" ו-"‎+972 50 1234567" הופכים שניהם ל-"0501234567".
    public static string Normalize(string? input)
    {
        var digits = new string((input ?? string.Empty).Where(char.IsAsciiDigit).ToArray());

        return digits.StartsWith("972") ? "0" + digits[3..].TrimStart('0') : digits;
    }

    public static bool IsValid(string normalized) =>
        normalized.Length is 9 or 10 && normalized.StartsWith('0');
}
