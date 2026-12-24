using System.ComponentModel.DataAnnotations;
using System.Net.Mail;
using GiveAid.Data;
using GiveAid.Models;
using GiveAid.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GiveAid.Pages;

public class InviteModel(
    GiveAidDbContext db,
    InvitationEmailSender emailSender,
    ILogger<InviteModel> logger) : PageModel
{
    [BindProperty]
    public InvitationInput Input { get; set; } = new();

    [TempData]
    public string? SuccessMessage { get; set; }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        if (string.Equals(Input.InviterEmail.Trim(), Input.RecipientEmail.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            ModelState.AddModelError("Input.RecipientEmail", "Enter a different email address for your friend.");
            return Page();
        }

        var invitation = new FriendInvitation
        {
            InviterName = Input.InviterName.Trim(),
            InviterEmail = Input.InviterEmail.Trim(),
            RecipientEmail = Input.RecipientEmail.Trim(),
            DeliveryStatus = "Pending",
            CreatedAtUtc = DateTime.UtcNow
        };
        db.FriendInvitations.Add(invitation);
        await db.SaveChangesAsync();

        try
        {
            await emailSender.SendAsync(invitation.InviterName, invitation.InviterEmail, invitation.RecipientEmail);
        }
        catch (InvalidOperationException exception)
        {
            logger.LogError(exception, "Invitation email configuration is incomplete.");
            return await MarkDeliveryFailedAsync(invitation);
        }
        catch (SmtpException exception)
        {
            logger.LogError(exception, "SMTP could not deliver invitation {InvitationId}.", invitation.Id);
            return await MarkDeliveryFailedAsync(invitation);
        }
        catch (FormatException exception)
        {
            logger.LogError(exception, "Invitation email configuration contains an invalid address.");
            return await MarkDeliveryFailedAsync(invitation);
        }
        catch (ArgumentException exception)
        {
            logger.LogError(exception, "Invitation email configuration contains an invalid SMTP setting.");
            return await MarkDeliveryFailedAsync(invitation);
        }

        invitation.DeliveryStatus = "Sent";
        await db.SaveChangesAsync();
        SuccessMessage = "Your invitation email was sent.";
        return RedirectToPage();
    }

    private async Task<IActionResult> MarkDeliveryFailedAsync(FriendInvitation invitation)
    {
        invitation.DeliveryStatus = "Failed";
        await db.SaveChangesAsync();
        ModelState.AddModelError(string.Empty, "We saved the invitation request, but could not deliver the email. Please try again later or contact the NGO team.");
        return Page();
    }

    public class InvitationInput
    {
        [Required, StringLength(120)]
        public string InviterName { get; set; } = string.Empty;

        [Required, EmailAddress, StringLength(254)]
        public string InviterEmail { get; set; } = string.Empty;

        [Required, EmailAddress, StringLength(254)]
        public string RecipientEmail { get; set; } = string.Empty;
    }
}
