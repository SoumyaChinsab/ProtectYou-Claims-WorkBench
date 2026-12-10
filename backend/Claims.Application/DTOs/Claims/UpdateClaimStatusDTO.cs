namespace Claims.Application.DTOs.Claims;

public class UpdateClaimStatusDTO
{
    public string Status { get; set; } = string.Empty;

    public string? Remarks { get; set; }
}