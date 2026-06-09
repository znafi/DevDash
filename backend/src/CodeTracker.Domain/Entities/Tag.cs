using CodeTracker.Domain.Common;

namespace CodeTracker.Domain.Entities;

/// <summary>A user-scoped label (e.g. "Angular", "Bug fix") attachable to sessions.</summary>
public class Tag : BaseEntity
{
    public Guid UserId { get; set; }
    public User? User { get; set; }

    public string Name { get; set; } = string.Empty;

    /// <summary>Hex color used by the dashboard for chart legends.</summary>
    public string Color { get; set; } = "#6366f1";

    public ICollection<SessionTag> SessionTags { get; set; } = new List<SessionTag>();
}
