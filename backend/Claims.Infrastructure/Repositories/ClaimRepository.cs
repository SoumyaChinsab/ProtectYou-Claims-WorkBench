using Claims.Application.Interfaces;
using Claims.Domain.Entities;
using Claims.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Claims.Infrastructure.Repositories;

public class ClaimRepository : IClaimRepository
{
    private readonly ClaimsDbContext _context;

    public ClaimRepository(ClaimsDbContext context)
    {
        _context = context;
    }

    public async Task<List<Claim>> GetAllAsync()
    {
        return await _context.Claims
            .Include(c => c.Claimant)
            .Include(c => c.Policy)
            .ThenInclude(p => p.Market)
            .Include(c => c.Adjuster)
            .ToListAsync();
    }

    public async Task<Claim?> GetByIdAsync(int claimId)
    {
        return await _context.Claims
            .Include(c => c.Claimant)
            .Include(c => c.Policy)
            .ThenInclude(p => p.Market)
            .Include(c => c.Event)
            .Include(c => c.Adjuster)
            .FirstOrDefaultAsync(c => c.ClaimId == claimId);
    }

    public async Task AddAsync(Claim claim)
    {
        await _context.Claims.AddAsync(claim);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ClaimantExistsAsync(int claimantId)
    {
    return await _context.Claimants
        .AnyAsync(c => c.ClaimantId == claimantId);
    }

    public async Task<Policy?> GetPolicyByIdAsync(int policyId)
    {
    return await _context.Policies
        .FirstOrDefaultAsync(p => p.PolicyId == policyId);
    }

    public async Task<bool> EventExistsAsync(int eventId)
    {
    return await _context.ClaimEvents
        .AnyAsync(e => e.EventId == eventId);
    }

    public async Task<bool> AdjusterExistsAsync(int adjusterId)
    {
    return await _context.Adjusters
        .AnyAsync(a => a.AdjusterId == adjusterId);
    }

    public async Task<Claimant?> GetClaimantByIdAsync(int claimantId)
    {
    return await _context.Claimants
        .FirstOrDefaultAsync(c => c.ClaimantId == claimantId);
    }

    public async Task AddActivityAsync(ClaimActivity activity)
    {
        await _context.ClaimActivities.AddAsync(activity);
    }
}