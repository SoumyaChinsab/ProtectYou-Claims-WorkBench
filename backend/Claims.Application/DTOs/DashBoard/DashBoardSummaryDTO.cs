namespace Claims.Application.DTOs.Dashboard;

public class DashboardSummaryDTO
{
    public int TotalClaims { get; set; }

    public int SubmittedClaims { get; set; }

    public int UnderReviewClaims { get; set; }

    public int ApprovedClaims { get; set; }

    public int RejectedClaims { get; set; }

    public decimal TotalEstimatedLiability { get; set; }

    public decimal TotalPaidAmount { get; set; }
}