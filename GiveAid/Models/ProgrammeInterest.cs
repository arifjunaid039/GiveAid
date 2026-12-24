namespace GiveAid.Models;

public class ProgrammeInterest
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string Programme { get; set; } = string.Empty;
    public string Availability { get; set; } = string.Empty;
    public string? Message { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}
