using CodeTracker.Application.Common.Exceptions;
using CodeTracker.Application.Common.Interfaces;
using CodeTracker.Application.Sessions.Dtos;
using CodeTracker.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CodeTracker.Application.Sessions;

public class SessionService : ISessionService
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUser _currentUser;

    public SessionService(IApplicationDbContext db, ICurrentUser currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public async Task<IReadOnlyList<SessionDto>> GetAllAsync(DateTime? from, DateTime? to, CancellationToken ct = default)
    {
        var userId = _currentUser.GetRequiredUserId();

        var query = _db.Sessions
            .AsNoTracking()
            .Where(s => s.UserId == userId);

        if (from is not null)
            query = query.Where(s => s.StartedAtUtc >= from);
        if (to is not null)
            query = query.Where(s => s.StartedAtUtc <= to);

        var sessions = await query
            .Include(s => s.SessionTags)
            .ThenInclude(st => st.Tag)
            .OrderByDescending(s => s.StartedAtUtc)
            .ToListAsync(ct);

        return sessions.Select(Map).ToList();
    }

    public async Task<SessionDto> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var session = await LoadOwnedSessionAsync(id, ct);
        return Map(session);
    }

    public async Task<SessionDto> CreateAsync(CreateSessionRequest request, CancellationToken ct = default)
    {
        var userId = _currentUser.GetRequiredUserId();
        ValidateRange(request.StartedAtUtc, request.EndedAtUtc);

        var session = new Session
        {
            UserId = userId,
            Title = request.Title.Trim(),
            Notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim(),
            StartedAtUtc = request.StartedAtUtc,
            EndedAtUtc = request.EndedAtUtc,
            ProductivityRating = request.ProductivityRating,
        };

        await AttachTagsAsync(session, request.TagIds, userId, ct);

        _db.Sessions.Add(session);
        await _db.SaveChangesAsync(ct);

        return Map(session);
    }

    public async Task<SessionDto> UpdateAsync(Guid id, UpdateSessionRequest request, CancellationToken ct = default)
    {
        var userId = _currentUser.GetRequiredUserId();
        ValidateRange(request.StartedAtUtc, request.EndedAtUtc);

        var session = await LoadOwnedSessionAsync(id, ct);

        session.Title = request.Title.Trim();
        session.Notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim();
        session.StartedAtUtc = request.StartedAtUtc;
        session.EndedAtUtc = request.EndedAtUtc;
        session.ProductivityRating = request.ProductivityRating;
        session.UpdatedAtUtc = DateTime.UtcNow;

        session.SessionTags.Clear();
        await AttachTagsAsync(session, request.TagIds, userId, ct);

        await _db.SaveChangesAsync(ct);

        return Map(session);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var session = await LoadOwnedSessionAsync(id, ct);
        _db.Sessions.Remove(session);
        await _db.SaveChangesAsync(ct);
    }

    private async Task<Session> LoadOwnedSessionAsync(Guid id, CancellationToken ct)
    {
        var userId = _currentUser.GetRequiredUserId();

        var session = await _db.Sessions
            .Include(s => s.SessionTags)
            .ThenInclude(st => st.Tag)
            .FirstOrDefaultAsync(s => s.Id == id, ct);

        if (session is null)
            throw new NotFoundException(nameof(Session), id);

        // Owners and admins may read/modify; everyone else is denied.
        if (session.UserId != userId && _currentUser.Role != Domain.Enums.UserRoles.Admin)
            throw new NotFoundException(nameof(Session), id);

        return session;
    }

    private async Task AttachTagsAsync(Session session, List<Guid> tagIds, Guid userId, CancellationToken ct)
    {
        if (tagIds.Count == 0)
            return;

        var distinctIds = tagIds.Distinct().ToList();

        var ownedTagIds = await _db.Tags
            .Where(t => t.UserId == userId && distinctIds.Contains(t.Id))
            .Select(t => t.Id)
            .ToListAsync(ct);

        var missing = distinctIds.Except(ownedTagIds).ToList();
        if (missing.Count > 0)
            throw new ValidationException($"Unknown or unauthorized tag id(s): {string.Join(", ", missing)}.");

        foreach (var tagId in ownedTagIds)
            session.SessionTags.Add(new SessionTag { SessionId = session.Id, TagId = tagId });
    }

    private static void ValidateRange(DateTime start, DateTime end)
    {
        if (end <= start)
            throw new ValidationException("EndedAtUtc must be after StartedAtUtc.");
    }

    private static SessionDto Map(Session s) => new(
        s.Id,
        s.Title,
        s.Notes,
        s.StartedAtUtc,
        s.EndedAtUtc,
        s.DurationMinutes,
        s.ProductivityRating,
        s.SessionTags
            .Where(st => st.Tag is not null)
            .Select(st => new SessionTagDto(st.Tag!.Id, st.Tag.Name, st.Tag.Color))
            .ToList(),
        s.CreatedAtUtc);
}
