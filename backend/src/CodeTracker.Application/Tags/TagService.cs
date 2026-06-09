using CodeTracker.Application.Common.Exceptions;
using CodeTracker.Application.Common.Interfaces;
using CodeTracker.Application.Tags.Dtos;
using CodeTracker.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CodeTracker.Application.Tags;

public class TagService : ITagService
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUser _currentUser;

    public TagService(IApplicationDbContext db, ICurrentUser currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public async Task<IReadOnlyList<TagDto>> GetAllAsync(CancellationToken ct = default)
    {
        var userId = _currentUser.GetRequiredUserId();

        return await _db.Tags
            .AsNoTracking()
            .Where(t => t.UserId == userId)
            .OrderBy(t => t.Name)
            .Select(t => new TagDto(t.Id, t.Name, t.Color, t.SessionTags.Count))
            .ToListAsync(ct);
    }

    public async Task<TagDto> CreateAsync(CreateTagRequest request, CancellationToken ct = default)
    {
        var userId = _currentUser.GetRequiredUserId();
        var name = request.Name.Trim();

        var duplicate = await _db.Tags.AnyAsync(t => t.UserId == userId && t.Name == name, ct);
        if (duplicate)
            throw new ConflictException($"A tag named '{name}' already exists.");

        var tag = new Tag
        {
            UserId = userId,
            Name = name,
            Color = request.Color,
        };

        _db.Tags.Add(tag);
        await _db.SaveChangesAsync(ct);

        return new TagDto(tag.Id, tag.Name, tag.Color, 0);
    }

    public async Task<TagDto> UpdateAsync(Guid id, UpdateTagRequest request, CancellationToken ct = default)
    {
        var userId = _currentUser.GetRequiredUserId();
        var tag = await LoadOwnedTagAsync(id, userId, ct);
        var name = request.Name.Trim();

        var duplicate = await _db.Tags.AnyAsync(t => t.UserId == userId && t.Name == name && t.Id != id, ct);
        if (duplicate)
            throw new ConflictException($"A tag named '{name}' already exists.");

        tag.Name = name;
        tag.Color = request.Color;
        tag.UpdatedAtUtc = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);

        var sessionCount = await _db.SessionTags.CountAsync(st => st.TagId == id, ct);
        return new TagDto(tag.Id, tag.Name, tag.Color, sessionCount);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var userId = _currentUser.GetRequiredUserId();
        var tag = await LoadOwnedTagAsync(id, userId, ct);

        _db.Tags.Remove(tag);
        await _db.SaveChangesAsync(ct);
    }

    private async Task<Tag> LoadOwnedTagAsync(Guid id, Guid userId, CancellationToken ct)
    {
        var tag = await _db.Tags.FirstOrDefaultAsync(t => t.Id == id, ct);
        if (tag is null || tag.UserId != userId)
            throw new NotFoundException(nameof(Tag), id);
        return tag;
    }
}
