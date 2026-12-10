
namespace Claims.Domain.Entities;
public class ClaimActivity
{
    public int ClaimActivityId { get; set; }

    public int ClaimId { get; set; }

    public int AdjusterId { get; set; }

    public string ActivityType { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public Claim Claim { get; set; } = null!;

    public Adjuster Adjuster { get; set; } = null!;
}