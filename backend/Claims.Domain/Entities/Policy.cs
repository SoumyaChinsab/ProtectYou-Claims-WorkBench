namespace Claims.Domain.Entities;

public class Policy
{
    public int PolicyId { get; set; }

    public string PolicyNumber { get; set; } = string.Empty;

    public string PolicyType { get; set; } = string.Empty;

    public decimal CoverageLimit { get; set; }

    public decimal Deductible { get; set; }

    public DateTime EffectiveDate { get; set; }

    public DateTime ExpiryDate { get; set; }

    public int MarketId { get; set; }

    // Navigation properties
    public Market Market { get; set; } = null!;

    public ICollection<Claim> Claims { get; set; }
        = new List<Claim>();
}
