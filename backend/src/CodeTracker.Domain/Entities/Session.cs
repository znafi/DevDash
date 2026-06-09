using CodeTracker.Domain.Common;

namespace CodeTracker.Domain.Entities;

/// <summary>A single coding session logged by a user.</summary>
public class Session : BaseEntity
{
    public Guid UserId { get; set; }
    public User? User { get; set; }

    public string Title { get; set; } = string.Empty;
    public string? Notes { get; set; }

    public DateTime StartedAtUtc { get; set; }
    public DateTime EndedAtUtc { get; set; }

    /// <summary>Optional self-reported focus/productivity score (1-5).</summary>
    public int? ProductivityRating { get; set; }

    public ICollection<SessionTag> SessionTags { get; set; } = new List<SessionTag>();

    /// <summary>Computed duration of the session in minutes.</summary>
    public int DurationMinutes => (int)Math.Round((EndedAtUtc - StartedAtUtc).TotalMinutes);
}
