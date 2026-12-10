namespace Claims.Domain.Entities;

public class Claimant
{
    public int ClaimantId { get; set; }

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string? Email { get; set; }  
    public string? Phone { get; set; } = string.Empty;

    public string? Address { get; set; } = string.Empty;

    // Navigation property
    public ICollection<Claim> Claims { get; set; }
        = new List<Claim>();
}