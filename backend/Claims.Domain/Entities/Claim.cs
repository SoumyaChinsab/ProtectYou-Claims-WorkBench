using Claims.Domain.Enums;
using Claims.Domain.Entities;

namespace Claims.Domain.Entities;

public class Claim
{
    public int ClaimId { get; set; }

    public string ClaimNumber { get; set; } = string.Empty;

    public ClaimType ClaimType { get; set; }

    public ClaimStatus Status { get; set; }

    public int ClaimantId { get; set; }

    public int PolicyId { get; set; }

    public int EventId { get; set; }

    public int AdjusterId { get; set; }

    public DateTime ReportedDate { get; set; }

    public decimal EstimatedLiability { get; set; }

    public decimal PaidAmount { get; set; }

    public Guid Version { get; set; } = Guid.NewGuid();

    public Claimant Claimant { get; set; } = null!;
    public ClaimEvent Event { get; set; } = null!;
    public Adjuster Adjuster { get; set; } = null!;
    public Policy Policy { get; set; } = null!;
    public ICollection<Document> Documents { get; set; }
        = new List<Document>();

    public ICollection<ClaimActivity> Activities { get; set; }
        = new List<ClaimActivity>();

    public ICollection<ClaimCommunication> Communications { get; set; }
        = new List<ClaimCommunication>();

    public ICollection<ClaimRepairer> ClaimRepairers { get; set; }
        = new List<ClaimRepairer>();


}
