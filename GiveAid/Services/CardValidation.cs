namespace GiveAid.Services;

public static class CardValidation
{
    public static bool TryValidate(string cardNumber, out string brand, out string lastFour)
    {
        if (string.IsNullOrEmpty(cardNumber)
            || cardNumber.Any(character => !(character is >= '0' and <= '9' or ' ' or '-')))
        {
            brand = "Unknown";
            lastFour = string.Empty;
            return false;
        }

        var digits = new string(cardNumber.Where(character => character is >= '0' and <= '9').ToArray());
        brand = GetBrand(digits);
        lastFour = digits.Length >= 4 ? digits[^4..] : string.Empty;

        return digits.Length is >= 13 and <= 19
            && brand != "Unknown"
            && PassesLuhn(digits);
    }

    public static bool IsExpiryValid(string expiry)
    {
        if (string.IsNullOrWhiteSpace(expiry))
        {
            return false;
        }

        var parts = expiry.Split('/');
        if (parts.Length != 2
            || !int.TryParse(parts[0], out var month)
            || !int.TryParse(parts[1], out var shortYear)
            || month is < 1 or > 12)
        {
            return false;
        }

        var year = 2000 + shortYear;
        var expiryMonth = new DateTime(year, month, 1);
        var currentMonth = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);
        return expiryMonth >= currentMonth;
    }

    private static string GetBrand(string digits)
    {
        if (digits.StartsWith('4') && digits.Length is 13 or 16 or 19)
        {
            return "Visa";
        }

        if (digits.Length == 15 && (digits.StartsWith("34") || digits.StartsWith("37")))
        {
            return "American Express";
        }

        if (digits.Length == 16
            && (int.TryParse(digits[..2], out var twoDigitPrefix) && twoDigitPrefix is >= 51 and <= 55
                || int.TryParse(digits[..4], out var fourDigitPrefix) && fourDigitPrefix is >= 2221 and <= 2720))
        {
            return "Mastercard";
        }

        if (digits.Length == 16
            && (digits.StartsWith("6011")
                || digits.StartsWith("65")
                || (int.TryParse(digits[..3], out var threeDigitPrefix) && threeDigitPrefix is >= 644 and <= 649)
                || (int.TryParse(digits[..6], out var sixDigitPrefix) && sixDigitPrefix is >= 622126 and <= 622925)))
        {
            return "Discover";
        }

        return "Unknown";
    }

    private static bool PassesLuhn(string digits)
    {
        var sum = 0;
        var doubleDigit = false;
        for (var index = digits.Length - 1; index >= 0; index--)
        {
            var digit = digits[index] - '0';
            if (doubleDigit)
            {
                digit *= 2;
                if (digit > 9)
                {
                    digit -= 9;
                }
            }

            sum += digit;
            doubleDigit = !doubleDigit;
        }

        return sum % 10 == 0;
    }
}
