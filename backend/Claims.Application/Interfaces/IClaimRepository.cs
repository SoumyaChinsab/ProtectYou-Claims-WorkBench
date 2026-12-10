using Claims.Domain.Entities;

namespace Claims.Application.Interfaces;

public interface IClaimRepository
{
    Task<List<Claim>> GetAllAsync();

    Task<Claim?> GetByIdAsync(int claimId);

    Task AddAsync(Claim claim);

    Task SaveChangesAsync();
    Task<bool> ClaimantExistsAsync(int claimantId);

    Task<Policy?> GetPolicyByIdAsync(int policyId);

    Task<bool> EventExistsAsync(int eventId);

    Task<bool> AdjusterExistsAsync(int adjusterId);
    
    Task<Claimant?> GetClaimantByIdAsync(int claimantId);

    Task AddActivityAsync(ClaimActivity activity);
}