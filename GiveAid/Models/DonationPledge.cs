namespace GiveAid.Models;

public class DonationPledge
{
    public int Id { get; set; }
    public string DonorName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Cause { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Frequency { get; set; } = string.Empty;
    public string PaymentStatus { get; set; } = "PledgeRecorded";
    public string? TransactionReference { get; set; }
    public string? CardBrand { get; set; }
    public string? CardType { get; set; }
    public string? CardLastFour { get; set; }
    public DateTime? ProcessedAtUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}
