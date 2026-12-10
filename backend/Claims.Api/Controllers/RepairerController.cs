
using Claims.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Claims.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RepairersController : ControllerBase
{
    private readonly ClaimsDbContext _context;

    public RepairersController(ClaimsDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetRepairers()
    {
        var repairers = await _context.Repairers
            .Select(r => new
            {
                r.RepairerId,
                r.Name,
                r.Email,
                r.Phone,
                r.Address,
                r.MarketId
            })
            .ToListAsync();

        return Ok(repairers);
    }


[HttpPost("assign")]
public async Task<IActionResult> AssignRepairer(
    int claimId,
    int repairerId)
{
    var claimExists = await _context.Claims
        .AnyAsync(c => c.ClaimId == claimId);

    if (!claimExists)
        return NotFound("Claim not found.");

    var repairerExists = await _context.Repairers
        .AnyAsync(r => r.RepairerId == repairerId);

    if (!repairerExists)
        return NotFound("Repairer not found.");

    var alreadyAssigned = await _context.ClaimRepairers
        .AnyAsync(cr => cr.ClaimId == claimId &&
                        cr.RepairerId == repairerId);

    if (alreadyAssigned)
        return BadRequest("Repairer is already assigned to this claim.");

    var assignment = new Claims.Domain.Entities.ClaimRepairer
    {
        ClaimId = claimId,
        RepairerId = repairerId,
        AssignedAt = DateTime.UtcNow
    };

    _context.ClaimRepairers.Add(assignment);
    await _context.SaveChangesAsync();

    return Ok(new { message = "Repairer assigned successfully." });
}

}
