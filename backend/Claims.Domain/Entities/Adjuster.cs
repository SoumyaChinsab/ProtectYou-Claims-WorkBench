namespace Claims.Domain.Entities;

public class Adjuster
{
    public int AdjusterId { get; set; }

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public int MarketId { get; set; }

    public bool IsActive { get; set; } = true;

    // Navigation properties
    public Market Market { get; set; } = null!;

    public ICollection<Claim> Claims { get; set; }
        = new List<Claim>();
}