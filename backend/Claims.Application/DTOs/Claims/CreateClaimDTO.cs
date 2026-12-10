namespace Claims.Application.DTOs.Claims;

public class CreateClaimDTO
{
    // Claim information
    public string ClaimType { get; set; } = string.Empty;

    public int ClaimantId { get; set; }

    public int PolicyId { get; set; }

    public int EventId { get; set; }

    public int AdjusterId { get; set; }

    public DateTime ReportedDate { get; set; }

    public decimal EstimatedLiability { get; set; }
}