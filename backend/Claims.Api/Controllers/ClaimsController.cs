using Claims.Application.DTOs.Claims;
using Claims.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Claims.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClaimsController : ControllerBase
{
    private readonly IClaimService _claimService;

    public ClaimsController(IClaimService claimService)
    {
        _claimService = claimService;
    }

    // GET: api/claims
    [HttpGet]
    public async Task<IActionResult> GetAllClaims()
    {
        var claims = await _claimService.GetAllClaimsAsync();
        return Ok(claims);
    }

    // GET: api/claims/5
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetClaimById(int id)
    {
        var claim = await _claimService.GetClaimByIdAsync(id);

        if (claim == null)
            return NotFound(new { message = "Claim not found." });

        return Ok(claim);
    }

    // POST: api/claims
    [HttpPost]
    public async Task<IActionResult> CreateClaim(
        [FromBody] CreateClaimDTO request)
    {
        try
    {
        var claimId = await _claimService.CreateClaimAsync(request);

        return CreatedAtAction(
            nameof(GetClaimById),
            new { id = claimId },
            new { claimId });
    }
    catch (ArgumentException ex)
    {
        return BadRequest(new { message = ex.Message });
    }
    }

    // PUT: api/claims/5/status
    [HttpPut("{id:int}/status")]
public async Task<IActionResult> UpdateClaimStatus(
    int id,
    [FromBody] UpdateClaimStatusDTO request)
{
    try
    {
        var updated = await _claimService.UpdateClaimStatusAsync(
            id, request);

        if (!updated)
            return NotFound(new { message = "Claim not found." });

        return NoContent();
    }
    catch (ArgumentException ex)
    {
        return BadRequest(new { message = ex.Message });
    }
}
}