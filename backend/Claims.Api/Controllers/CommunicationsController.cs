
using Claims.Domain.Entities;
using Claims.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Claims.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CommunicationsController : ControllerBase
{
    private readonly ClaimsDbContext _context;

    public CommunicationsController(ClaimsDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> SendCommunication(
        [FromBody] ClaimCommunication communication)
    {
        var claimExists = await _context.Claims
            .AnyAsync(c => c.ClaimId == communication.ClaimId);

        if (!claimExists)
            return NotFound("Claim not found.");

        var adjusterExists = await _context.Adjusters
            .AnyAsync(a => a.AdjusterId == communication.AdjusterId);

        if (!adjusterExists)
            return BadRequest("Adjuster not found.");

        if (string.IsNullOrWhiteSpace(communication.Message) ||
            string.IsNullOrWhiteSpace(communication.RecipientName))
            return BadRequest("Recipient name and message are required.");

        communication.ClaimCommunicationId = 0;
        communication.SentAt = DateTime.UtcNow;

        _context.ClaimCommunications.Add(communication);
        await _context.SaveChangesAsync();

        return Ok(communication);
    }

    [HttpGet("claim/{claimId}")]
    public async Task<IActionResult> GetCommunications(int claimId)
    {
        var communications = await _context.ClaimCommunications
            .Where(c => c.ClaimId == claimId)
            .OrderByDescending(c => c.SentAt)
            .Select(c => new
            {
                c.ClaimCommunicationId,
                c.RecipientName,
                c.RecipientType,
                c.Message,
                c.SentAt
            })
            .ToListAsync();

        return Ok(communications);
    }
}
