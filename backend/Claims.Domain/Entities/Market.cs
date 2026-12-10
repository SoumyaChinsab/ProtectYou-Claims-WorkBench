
namespace Claims.Domain.Entities;
public class Market
{
    public int MarketId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string CountryCode { get; set; } = string.Empty;

    public string CurrencyCode { get; set; } = string.Empty;

    // Navigation properties
    public ICollection<Policy> Policies { get; set; }
        = new List<Policy>();

    public ICollection<Adjuster> Adjusters { get; set; }
        = new List<Adjuster>();

    public ICollection<Repairer> Repairers { get; set; }
        = new List<Repairer>();
}