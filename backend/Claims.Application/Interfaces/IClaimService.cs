using Claims.Application.DTOs.Claims;

namespace Claims.Application.Interfaces;

public interface IClaimService
{
    Task<List<ClaimListDTO>> GetAllClaimsAsync();

    Task<ClaimDetailsDTO?> GetClaimByIdAsync(int claimId);

    Task<int> CreateClaimAsync(CreateClaimDTO request);

    Task<bool> UpdateClaimStatusAsync(
        int claimId,
        UpdateClaimStatusDTO request);
}