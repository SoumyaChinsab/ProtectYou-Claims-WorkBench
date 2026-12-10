using Claims.Application.DTOs.Claims;
using Claims.Application.Interfaces;
using Claims.Domain.Entities;
using Claims.Domain.Enums;

namespace Claims.Application.Services;

public class ClaimService : IClaimService
{
    private readonly IClaimRepository _claimRepository;

    public ClaimService(IClaimRepository claimRepository)
    {
        _claimRepository = claimRepository;
    }

    public async Task<List<ClaimListDTO>> GetAllClaimsAsync()
    {
        var claims = await _claimRepository.GetAllAsync();

        return claims.Select(c => new ClaimListDTO
        {
            ClaimId = c.ClaimId,
            ClaimNumber = c.ClaimNumber,
            ClaimType = c.ClaimType.ToString(),
            Status = c.Status.ToString(),
            ClaimantName = $"{c.Claimant.FirstName} {c.Claimant.LastName}",
            PolicyNumber = c.Policy.PolicyNumber,
            MarketName = c.Policy.Market.Name,
            AdjusterName = $"{c.Adjuster.FirstName} {c.Adjuster.LastName}",
            ReportedDate = c.ReportedDate,
            EstimatedLiability = c.EstimatedLiability,
            PaidAmount = c.PaidAmount
        }).ToList();
    }

    public async Task<ClaimDetailsDTO?> GetClaimByIdAsync(int claimId)
    {
        var c = await _claimRepository.GetByIdAsync(claimId);

        if (c == null)
            return null;

        return new ClaimDetailsDTO
        {
            ClaimId = c.ClaimId,
            ClaimNumber = c.ClaimNumber,
            ClaimType = c.ClaimType.ToString(),
            Status = c.Status.ToString(),
            ClaimantName = $"{c.Claimant.FirstName} {c.Claimant.LastName}",
            ClaimantEmail = c.Claimant.Email,
            ClaimantPhone = c.Claimant.Phone,
            PolicyNumber = c.Policy.PolicyNumber,
            PolicyType = c.Policy.PolicyType,
            CoverageLimit = c.Policy.CoverageLimit,
            Deductible = c.Policy.Deductible,
            EventType = c.Event.EventType,
            EventDate = c.Event.EventDate,
            EventDescription = c.Event.Description,
            EventLocation = c.Event.Location,
            MarketName = c.Policy.Market.Name,
            AdjusterName = $"{c.Adjuster.FirstName} {c.Adjuster.LastName}",
            ReportedDate = c.ReportedDate,
            EstimatedLiability = c.EstimatedLiability,
            PaidAmount = c.PaidAmount
        };
    }

    public async Task<int> CreateClaimAsync(CreateClaimDTO request)
    {
        if (!await _claimRepository.ClaimantExistsAsync(request.ClaimantId))
        {
            throw new ArgumentException("Invalid claimant ID.");
        }

        var claimant = await _claimRepository.GetClaimantByIdAsync(request.ClaimantId);

        if (string.IsNullOrWhiteSpace(claimant?.Email) &&string.IsNullOrWhiteSpace(claimant?.Phone))
        {
            throw new ArgumentException("Claimant must have either an email address or phone number.");
        }

        var policy = await _claimRepository.GetPolicyByIdAsync(request.PolicyId);

        if (policy == null)
        {
            throw new ArgumentException("Invalid policy ID.");
        }

        if (!await _claimRepository.EventExistsAsync(request.EventId))
        {
            throw new ArgumentException("Invalid claim event ID.");
        }

        if (!await _claimRepository.AdjusterExistsAsync(request.AdjusterId))
        {
            throw new ArgumentException("Invalid adjuster ID.");
        }

        if (!Enum.TryParse<ClaimType>(
                request.ClaimType, true, out var claimType))
        {
            throw new ArgumentException("Invalid claim type.");
        }

        if (policy.PolicyType != claimType.ToString())
        {
        throw new ArgumentException(
        "Claim type must match the policy type.");
        }

        if (request.ReportedDate < policy.EffectiveDate ||
        request.ReportedDate > policy.ExpiryDate)
        {
        throw new ArgumentException(
        "The policy is not active on the reported date.");
        }

        if (request.EstimatedLiability <= 0)
        {
        throw new ArgumentException(
        "Estimated liability must be greater than zero.");
        }

        if (request.EstimatedLiability > policy.CoverageLimit)
        {
        throw new ArgumentException(
        "Estimated liability cannot exceed the policy coverage limit.");
        }
        var claim = new Claim
        {
            ClaimNumber = $"CLM-{Guid.NewGuid().ToString("N")[..8].ToUpper()}",
            ClaimType = claimType,
            Status = ClaimStatus.Submitted,
            ClaimantId = request.ClaimantId,
            PolicyId = request.PolicyId,
            EventId = request.EventId,
            AdjusterId = request.AdjusterId,
            ReportedDate = request.ReportedDate,
            EstimatedLiability = request.EstimatedLiability,
            PaidAmount = 0,
            Version = Guid.NewGuid()
        };

        await _claimRepository.AddAsync(claim);
        await _claimRepository.SaveChangesAsync();

        return claim.ClaimId;
    }

    public async Task<bool> UpdateClaimStatusAsync(
        int claimId,
        UpdateClaimStatusDTO request)
    {
        var claim = await _claimRepository.GetByIdAsync(claimId);

        if (claim == null)
            return false;

        if (!Enum.TryParse<ClaimStatus>(
                request.Status, true, out var newStatus))
        {
            throw new ArgumentException("Invalid claim status.");
        }

        var allowedTransitions = new Dictionary<ClaimStatus, List<ClaimStatus>>
{
    [ClaimStatus.Submitted] = new()
    {
        ClaimStatus.UnderReview
    },

    [ClaimStatus.UnderReview] = new()
    {
        ClaimStatus.MoreInformationRequired,
        ClaimStatus.Approved,
        ClaimStatus.Rejected
    },

    [ClaimStatus.MoreInformationRequired] = new()
    {
        ClaimStatus.UnderReview
    },

    [ClaimStatus.Approved] = new()
    {
        ClaimStatus.Settled
    },

    [ClaimStatus.Settled] = new()
    {
        ClaimStatus.Closed
    },

    [ClaimStatus.Rejected] = new(),

    [ClaimStatus.Closed] = new()
};

if (!allowedTransitions[claim.Status].Contains(newStatus))
{
    throw new ArgumentException(
        $"Cannot change claim status from {claim.Status} to {newStatus}.");
}

        var oldStatus = claim.Status;

claim.Status = newStatus;
claim.Version = Guid.NewGuid();

var activity = new ClaimActivity
{
    ClaimId = claim.ClaimId,
    AdjusterId = claim.AdjusterId,
    ActivityType = "StatusChanged",
    Description = $"Status changed from {oldStatus} to {newStatus}",
    CreatedAt = DateTime.UtcNow
};

await _claimRepository.AddActivityAsync(activity);

await _claimRepository.SaveChangesAsync();

return true;
    }
}