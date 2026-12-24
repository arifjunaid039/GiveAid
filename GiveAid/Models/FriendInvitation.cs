namespace GiveAid.Models;

public class FriendInvitation
{
    public int Id { get; set; }
    public string InviterName { get; set; } = string.Empty;
    public string InviterEmail { get; set; } = string.Empty;
    public string RecipientEmail { get; set; } = string.Empty;
    public string DeliveryStatus { get; set; } = "Pending";
    public DateTime CreatedAtUtc { get; set; }
}
