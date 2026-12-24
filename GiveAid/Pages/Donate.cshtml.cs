using System.ComponentModel.DataAnnotations;
using GiveAid.Data;
using GiveAid.Models;
using GiveAid.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GiveAid.Pages;

public class DonateModel(GiveAidDbContext db) : PageModel
{
    [BindProperty]
    public DonationInput Input { get; set; } = new();

    [TempData]
    public string? SuccessMessage { get; set; }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            ClearSensitiveCardFields();
            return Page();
        }

        if (!CardValidation.TryValidate(Input.CardNumber, out var cardBrand, out var lastFour))
        {
            ModelState.AddModelError("Input.CardNumber", "Enter a valid card number.");
        }
        else if ((cardBrand == "American Express" && Input.SecurityCode.Length != 4)
            || (cardBrand != "American Express" && Input.SecurityCode.Length != 3))
        {
            ModelState.AddModelError("Input.SecurityCode", "Enter the security code length shown on your card.");
        }

        if (!CardValidation.IsExpiryValid(Input.Expiry))
        {
            ModelState.AddModelError("Input.Expiry", "Enter a valid future expiry date in MM/YY format.");
        }

        if (!ModelState.IsValid)
        {
            ClearSensitiveCardFields();
            return Page();
        }

        db.DonationPledges.Add(new DonationPledge
        {
            DonorName = Input.Name.Trim(),
            Email = Input.Email.Trim(),
            Cause = Input.Cause,
            Amount = Input.Amount,
            Frequency = Input.Frequency,
            PaymentStatus = "SimulatedApproved",
            TransactionReference = $"SIM-{Guid.NewGuid():N}",
            CardBrand = cardBrand,
            CardType = Input.CardType,
            CardLastFour = lastFour,
            ProcessedAtUtc = DateTime.UtcNow,
            CreatedAtUtc = DateTime.UtcNow
        });
        await db.SaveChangesAsync();

        SuccessMessage = "Your simulated donation was validated and recorded. No payment was taken.";
        return RedirectToPage();
    }

    private void ClearSensitiveCardFields()
    {
        ModelState.SetModelValue("Input.CardNumber", new ValueProviderResult(string.Empty));
        ModelState.SetModelValue("Input.Expiry", new ValueProviderResult(string.Empty));
        ModelState.SetModelValue("Input.SecurityCode", new ValueProviderResult(string.Empty));
        ModelState.SetModelValue("Input.CardholderName", new ValueProviderResult(string.Empty));
        Input.CardNumber = string.Empty;
        Input.Expiry = string.Empty;
        Input.SecurityCode = string.Empty;
        Input.CardholderName = string.Empty;
    }

    public class DonationInput
    {
        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required, EmailAddress, StringLength(254)]
        public string Email { get; set; } = string.Empty;

        [Required, StringLength(80)]
        [RegularExpression("Children's Welfare|Education|Healthcare|Disabled Persons|Women & Youth|Elderly Care")]
        public string Cause { get; set; } = string.Empty;

        [Range(typeof(decimal), "1", "1000000")]
        public decimal Amount { get; set; }

        [Required, RegularExpression("One-time|Monthly")]
        public string Frequency { get; set; } = "One-time";

        [Required, RegularExpression("Credit card|Debit card")]
        public string CardType { get; set; } = string.Empty;

        [Required, StringLength(80)]
        public string CardholderName { get; set; } = string.Empty;

        [Required, RegularExpression(@"^[0-9 -]{13,23}$")]
        public string CardNumber { get; set; } = string.Empty;

        [Required, RegularExpression(@"^(0[1-9]|1[0-2])\/[0-9]{2}$")]
        public string Expiry { get; set; } = string.Empty;

        [Required, RegularExpression(@"^[0-9]{3,4}$")]
        public string SecurityCode { get; set; } = string.Empty;
    }
}
