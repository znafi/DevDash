using System.ComponentModel.DataAnnotations;

namespace CodeTracker.Application.Sessions.Dtos;

public record CreateSessionRequest
{
    [Required, MaxLength(200)]
    public string Title { get; init; } = string.Empty;

    [MaxLength(2000)]
    public string? Notes { get; init; }

    [Required]
    public DateTime StartedAtUtc { get; init; }

    [Required]
    public DateTime EndedAtUtc { get; init; }

    [Range(1, 5)]
    public int? ProductivityRating { get; init; }

    /// <summary>Ids of existing tags (owned by the user) to attach.</summary>
    public List<Guid> TagIds { get; init; } = new();
}

public record UpdateSessionRequest
{
    [Required, MaxLength(200)]
    public string Title { get; init; } = string.Empty;

    [MaxLength(2000)]
    public string? Notes { get; init; }

    [Required]
    public DateTime StartedAtUtc { get; init; }

    [Required]
    public DateTime EndedAtUtc { get; init; }

    [Range(1, 5)]
    public int? ProductivityRating { get; init; }

    public List<Guid> TagIds { get; init; } = new();
}

public record SessionTagDto(Guid Id, string Name, string Color);

public record SessionDto(
    Guid Id,
    string Title,
    string? Notes,
    DateTime StartedAtUtc,
    DateTime EndedAtUtc,
    int DurationMinutes,
    int? ProductivityRating,
    IReadOnlyList<SessionTagDto> Tags,
    DateTime CreatedAtUtc);
