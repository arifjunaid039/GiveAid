using System.ComponentModel.DataAnnotations;
using GiveAid.Data;
using GiveAid.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GiveAid.Pages;

public class ProgramsModel(GiveAidDbContext db) : PageModel
{
    [BindProperty]
    public ProgrammeInterestInput Interest { get; set; } = new();

    [TempData]
    public string? SuccessMessage { get; set; }

    public async Task<IActionResult> OnPostInterestAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        db.ProgrammeInterests.Add(new ProgrammeInterest
        {
            FullName = Interest.FullName.Trim(),
            Email = Interest.Email.Trim(),
            Phone = Interest.Phone?.Trim(),
            Programme = Interest.Programme,
            Availability = Interest.Availability,
            Message = string.IsNullOrWhiteSpace(Interest.Message) ? null : Interest.Message.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        });
        await db.SaveChangesAsync();

        SuccessMessage = "Your programme interest has been sent to our team.";
        return RedirectToPage();
    }

    public class ProgrammeInterestInput
    {
        [Required, StringLength(120)]
        public string FullName { get; set; } = string.Empty;

        [Required, EmailAddress, StringLength(254)]
        public string Email { get; set; } = string.Empty;

        [Phone, StringLength(30)]
        public string? Phone { get; set; }

        [Required]
        [RegularExpression("School Readiness|Mobile Health Clinic|Inclusive Learning|Family Support")]
        public string Programme { get; set; } = string.Empty;

        [Required]
        [RegularExpression("Weekdays|Weekends|Flexible")]
        public string Availability { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Message { get; set; }
    }
}
