using Claims.Application.DTOs.Dashboard;
using Claims.Application.Interfaces;
using Claims.Domain.Enums;

namespace Claims.Application.Services;

public class DashboardService : IDashboardService
{
    private readonly IClaimRepository _claimRepository;

    public DashboardService(IClaimRepository claimRepository)
    {
        _claimRepository = claimRepository;
    }

    public async Task<DashboardSummaryDTO> GetSummaryAsync()
    {
        var claims = await _claimRepository.GetAllAsync();

        return new DashboardSummaryDTO
        {
            TotalClaims = claims.Count,

            SubmittedClaims = claims.Count(
                c => c.Status == ClaimStatus.Submitted),

            UnderReviewClaims = claims.Count(
                c => c.Status == ClaimStatus.UnderReview),

            ApprovedClaims = claims.Count(
                c => c.Status == ClaimStatus.Approved),

            RejectedClaims = claims.Count(
                c => c.Status == ClaimStatus.Rejected),

            TotalEstimatedLiability = claims.Sum(
                c => c.EstimatedLiability),

            TotalPaidAmount = claims.Sum(
                c => c.PaidAmount)
        };
    }
}