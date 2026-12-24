using System.Net;
using System.Net.Mail;

namespace GiveAid.Services;

public class InvitationEmailSender(IConfiguration configuration)
{
    public async Task SendAsync(
        string inviterName,
        string inviterEmail,
        string recipientEmail,
        CancellationToken cancellationToken = default)
    {
        var host = configuration["Mail:Smtp:Host"];
        var fromAddress = configuration["Mail:FromAddress"];
        if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(fromAddress))
        {
            throw new InvalidOperationException("SMTP host and sender address must be configured.");
        }

        var port = configuration.GetValue("Mail:Smtp:Port", 587);
        var enableSsl = configuration.GetValue("Mail:Smtp:EnableSsl", true);
        var username = configuration["Mail:Smtp:Username"];
        var password = configuration["Mail:Smtp:Password"];
        var fromName = configuration["Mail:FromName"] ?? "GiveAid";
        var siteUrl = configuration["Mail:SiteUrl"] ?? "https://giveaid.org";

        using var message = new MailMessage
        {
            From = new MailAddress(fromAddress, fromName),
            Subject = "A friend invited you to support GiveAid",
            Body = $"{inviterName} ({inviterEmail}) would like you to learn about GiveAid and its community programmes.\n\nVisit {siteUrl} to learn more.\n\nThis invitation was sent at the request of {inviterName}.",
            IsBodyHtml = false
        };
        message.To.Add(new MailAddress(recipientEmail));
        message.ReplyToList.Add(new MailAddress(inviterEmail, inviterName));

        using var client = new SmtpClient(host, port)
        {
            EnableSsl = enableSsl,
            DeliveryMethod = SmtpDeliveryMethod.Network,
            UseDefaultCredentials = string.IsNullOrWhiteSpace(username),
            Credentials = string.IsNullOrWhiteSpace(username)
                ? CredentialCache.DefaultNetworkCredentials
                : new NetworkCredential(username, password)
        };

        await client.SendMailAsync(message, cancellationToken);
    }
}
