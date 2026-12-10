namespace Claims.Application.DTOs.Claims;

public class ClaimListDTO
{
    public int ClaimId { get; set; }

    public string ClaimNumber { get; set; } = string.Empty;

    public string ClaimType { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public string ClaimantName { get; set; } = string.Empty;

    public string PolicyNumber { get; set; } = string.Empty;

    public string MarketName { get; set; } = string.Empty;

    public string AdjusterName { get; set; } = string.Empty;

    public DateTime ReportedDate { get; set; }

    public decimal EstimatedLiability { get; set; }

    public decimal PaidAmount { get; set; }
}