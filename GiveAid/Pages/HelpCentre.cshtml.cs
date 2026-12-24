using System.ComponentModel.DataAnnotations;
using GiveAid.Data;
using GiveAid.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GiveAid.Pages;

public class HelpCentreModel(GiveAidDbContext db) : PageModel
{
    [BindProperty]
    public EnquiryInput Input { get; set; } = new();

    [TempData]
    public string? SuccessMessage { get; set; }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        db.ContactMessages.Add(new ContactMessage
        {
            Name = Input.Name.Trim(),
            Email = Input.Email.Trim(),
            Phone = Input.Phone?.Trim(),
            Topic = Input.Topic,
            Message = Input.Message.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        });
        await db.SaveChangesAsync();

        SuccessMessage = "Your enquiry has been sent to our team.";
        return RedirectToPage();
    }

    public class EnquiryInput
    {
        [Required, StringLength(120)]
        public string Name { get; set; } = string.Empty;

        [Required, EmailAddress, StringLength(254)]
        public string Email { get; set; } = string.Empty;

        [Phone, StringLength(30)]
        public string? Phone { get; set; }

        [Required, RegularExpression("General enquiry|Donation|Volunteer interest|Invite friends|NGO partnership")]
        public string Topic { get; set; } = "General enquiry";

        [Required, StringLength(3000, MinimumLength = 10)]
        public string Message { get; set; } = string.Empty;
    }
}
