namespace CodeTracker.Domain.Entities;

/// <summary>Join entity for the many-to-many relationship between sessions and tags.</summary>
public class SessionTag
{
    public Guid SessionId { get; set; }
    public Session? Session { get; set; }

    public Guid TagId { get; set; }
    public Tag? Tag { get; set; }
}
