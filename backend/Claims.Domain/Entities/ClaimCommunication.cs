
namespace Claims.Domain.Entities;
public class ClaimCommunication
{
    public int ClaimCommunicationId { get; set; }

    public int ClaimId { get; set; }

    public int AdjusterId { get; set; }

    public string RecipientType { get; set; } = string.Empty;

    public string RecipientName { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;

    public DateTime SentAt { get; set; }

    public Claim? Claim { get; set; } = null!;

    public Adjuster? Adjuster { get; set; } = null!;
}