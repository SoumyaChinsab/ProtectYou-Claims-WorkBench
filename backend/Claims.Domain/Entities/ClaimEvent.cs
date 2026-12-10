namespace Claims.Domain.Entities;


public class ClaimEvent
{
    public int EventId { get; set; }

    public string EventType { get; set; } = string.Empty;

    public DateTime EventDate { get; set; }

    public string Description { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    // Navigation property
    public ICollection<Claim> Claims { get; set; }
        = new List<Claim>();
}