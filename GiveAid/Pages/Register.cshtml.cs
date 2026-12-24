using System.ComponentModel.DataAnnotations;
using GiveAid.Data;
using GiveAid.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GiveAid.Pages;

public class RegisterModel(GiveAidDbContext db) : PageModel
{
    [BindProperty]
    public RegistrationInput Input { get; set; } = new();

    [TempData]
    public string? SuccessMessage { get; set; }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var email = Input.Email.Trim();
        if (await db.Supporters.AnyAsync(supporter => supporter.Email == email))
        {
            ModelState.AddModelError("Input.Email", "An account with this email already exists.");
            return Page();
        }

        var supporter = new Supporter
        {
            FirstName = Input.FirstName.Trim(),
            LastName = Input.LastName.Trim(),
            Email = email,
            Phone = Input.Phone?.Trim(),
            Profession = Input.Profession.Trim(),
            Organization = string.IsNullOrWhiteSpace(Input.Organization) ? null : Input.Organization.Trim(),
            Interest = Input.Interest,
            CreatedAtUtc = DateTime.UtcNow
        };
        db.Supporters.Add(supporter);
        await db.SaveChangesAsync();

        SuccessMessage = "Your supporter profile has been created.";
        return RedirectToPage();
    }

    public class RegistrationInput
    {
        [Required, StringLength(80)]
        public string FirstName { get; set; } = string.Empty;

        [Required, StringLength(80)]
        public string LastName { get; set; } = string.Empty;

        [Required, EmailAddress, StringLength(254)]
        public string Email { get; set; } = string.Empty;

        [Phone, StringLength(30)]
        public string? Phone { get; set; }

        [Required, StringLength(120)]
        public string Profession { get; set; } = string.Empty;

        [StringLength(120)]
        public string? Organization { get; set; }

        [Required, StringLength(80)]
        [RegularExpression("Children's welfare|Education|Healthcare|Community care|Volunteering")]
        public string Interest { get; set; } = "Children's welfare";
    }
}
