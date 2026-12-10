using Claims.Infrastructure.Data;
using Claims.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Claims.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DocumentsController : ControllerBase
{
    private readonly ClaimsDbContext _context;
    private readonly IWebHostEnvironment _environment;

    public DocumentsController(ClaimsDbContext context,
        IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    [HttpPost("upload")]
    public async Task<IActionResult> Upload(
        int claimId,
        int adjusterId,
        IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest("Please select a file.");

        if (file.Length > 10 * 1024 * 1024)
            return BadRequest("Maximum file size is 10 MB.");

        var claimExists = await _context.Claims
            .AnyAsync(c => c.ClaimId == claimId);

        if (!claimExists)
            return NotFound("Claim not found.");

        var adjusterExists = await _context.Adjusters
            .AnyAsync(a => a.AdjusterId == adjusterId);

        if (!adjusterExists)
            return BadRequest("Adjuster not found.");

        var uploadFolder = Path.Combine(
            _environment.ContentRootPath, "Uploads");

        Directory.CreateDirectory(uploadFolder);

        var storedFileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
        var storagePath = Path.Combine(uploadFolder, storedFileName);

        await using (var stream = new FileStream(storagePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        var document = new Document
        {
            ClaimId = claimId,
            FileName = Path.GetFileName(file.FileName),
            StoredFileName = storedFileName,
            ContentType = file.ContentType,
            FileSizeBytes = file.Length,
            StoragePath = storagePath,
            UploadedByAdjusterId = adjusterId,
            UploadedAt = DateTime.UtcNow
        };

        _context.Documents.Add(document);
        await _context.SaveChangesAsync();

        return Ok(document);
    }

    [HttpGet("claim/{claimId}")]
public async Task<IActionResult> GetDocumentsByClaim(int claimId)
{
    var claimExists = await _context.Claims
        .AnyAsync(c => c.ClaimId == claimId);

    if (!claimExists)
        return NotFound("Claim not found.");

    var documents = await _context.Documents
        .Where(d => d.ClaimId == claimId)
        .Select(d => new
        {
            d.DocumentId,
            d.FileName,
            d.ContentType,
            d.FileSizeBytes,
            d.UploadedAt
        })
        .ToListAsync();

    return Ok(documents);
}
}