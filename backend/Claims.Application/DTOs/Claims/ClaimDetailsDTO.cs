namespace Claims.Application.DTOs.Claims;

public class ClaimDetailsDTO
{
    public int ClaimId { get; set; }

    public string ClaimNumber { get; set; } = string.Empty;

    public string ClaimType { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    // Claimant details
    public string ClaimantName { get; set; } = string.Empty;

    public string? ClaimantEmail { get; set; }

    public string? ClaimantPhone { get; set; }

    // Policy details
    public string PolicyNumber { get; set; } = string.Empty;

    public string PolicyType { get; set; } = string.Empty;

    public decimal CoverageLimit { get; set; }

    public decimal Deductible { get; set; }

    // Event details
    public string EventType { get; set; } = string.Empty;

    public DateTime EventDate { get; set; }

    public string EventDescription { get; set; } = string.Empty;

    public string EventLocation { get; set; } = string.Empty;

    // Assignment details
    public string MarketName { get; set; } = string.Empty;

    public string AdjusterName { get; set; } = string.Empty;

    // Financial details
    public DateTime ReportedDate { get; set; }

    public decimal EstimatedLiability { get; set; }

    public decimal PaidAmount { get; set; }
}