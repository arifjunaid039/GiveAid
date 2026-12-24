using System.ComponentModel.DataAnnotations;
using GiveAid.Data;
using GiveAid.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GiveAid.Pages;

public class ContactModel(GiveAidDbContext db) : PageModel
{
    [BindProperty]
    public MessageInput Input { get; set; } = new();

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
            Topic = "Contact",
            Message = Input.Message.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        });
        await db.SaveChangesAsync();

        SuccessMessage = "Thanks for getting in touch. Your message has been received.";
        return RedirectToPage();
    }

    public class MessageInput
    {
        [Required, StringLength(120)]
        public string Name { get; set; } = string.Empty;

        [Required, EmailAddress, StringLength(254)]
        public string Email { get; set; } = string.Empty;

        [Required, StringLength(3000, MinimumLength = 10)]
        public string Message { get; set; } = string.Empty;
    }
}
