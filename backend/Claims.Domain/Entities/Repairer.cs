
namespace Claims.Domain.Entities;
public class Repairer
{
    public int RepairerId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Email { get; set; } = string.Empty;

    public string? Phone { get; set; } = string.Empty;

    public string? Address { get; set; } = string.Empty;

    public int MarketId { get; set; }

    // Navigation properties
    public Market Market { get; set; } = null!;

    public ICollection<ClaimRepairer> ClaimRepairers { get; set; }
        = new List<ClaimRepairer>();
}