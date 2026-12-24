namespace GiveAid.Models;

public class Supporter
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string Profession { get; set; } = string.Empty;
    public string? Organization { get; set; }
    public string Interest { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
}
