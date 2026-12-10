
namespace Claims.Domain.Entities;
public class ClaimRepairer
{
    public int ClaimId { get; set; }

    public int RepairerId { get; set; }

    public DateTime AssignedAt { get; set; }

    // Navigation properties
    public Claim Claim { get; set; } = null!;

    public Repairer Repairer { get; set; } = null!;
}