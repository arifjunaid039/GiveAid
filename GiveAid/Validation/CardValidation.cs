using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace GiveAid.Validation;

public static class Card
{
    public static string Digits(string? v) => Regex.Replace(v ?? "", @"[\s-]", "");

    public static int[] Lengths(string d) =>
        Regex.IsMatch(d, "^3[47]") ? new[] { 15 } :
        Regex.IsMatch(d, "^4") ? new[] { 13, 16, 19 } :
        Regex.IsMatch(d, "^(5[1-5]|222[1-9]|22[3-9]|2[3-6]|27[01]|2720)") ? new[] { 16 } :
        Regex.IsMatch(d, "^(6011|65|64[4-9])") ? new[] { 16, 19 } :
        Regex.IsMatch(d, "^62") ? new[] { 16, 17, 18, 19 } : Array.Empty<int>();

    public static bool IsValid(string? v)
    {
        var d = Digits(v);
        if (!Regex.IsMatch(d, "^[0-9]{13,19}$") || !Lengths(d).Contains(d.Length) || d.Distinct().Count() == 1)
            return false;
        var sum = d.Reverse().Select((c, i) => (c - '0') * (i % 2 + 1)).Sum(n => n > 9 ? n - 9 : n);
        return sum % 10 == 0;
    }
}

public class CardNumberAttribute : ValidationAttribute
{
    public CardNumberAttribute() : base("Card number is invalid.") { }
    public override bool IsValid(object? value) => value is null || Card.IsValid(value as string);
}

public class CardExpiryAttribute : ValidationAttribute
{
    public CardExpiryAttribute() : base("Card expiry is invalid or in the past.") { }
    public override bool IsValid(object? value)
    {
        if (value is null) return true;
        var m = Regex.Match((string)value, @"^(0[1-9]|1[0-2])/([0-9]{2})$");
        if (!m.Success) return false;
        var now = DateTime.UtcNow;
        var diff = (2000 + int.Parse(m.Groups[2].Value) - now.Year) * 12 + int.Parse(m.Groups[1].Value) - now.Month;
        return diff is >= 0 and <= 240;
    }
}

public class SecurityCodeAttribute : ValidationAttribute
{
    private readonly string _cardProperty;
    public SecurityCodeAttribute(string cardProperty) => _cardProperty = cardProperty;

    protected override ValidationResult? IsValid(object? value, ValidationContext ctx)
    {
        if (value is null) return ValidationResult.Success;
        var number = ctx.ObjectType.GetProperty(_cardProperty)?.GetValue(ctx.ObjectInstance) as string;
        var length = Regex.IsMatch(Card.Digits(number), "^3[47]") ? 4 : 3;
        return Regex.IsMatch((string)value, $"^[0-9]{{{length}}}$")
            ? ValidationResult.Success
            : new ValidationResult($"Security code must be {length} digits.", new[] { ctx.MemberName! });
    }
}