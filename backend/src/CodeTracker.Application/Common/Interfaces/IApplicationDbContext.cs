using CodeTracker.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CodeTracker.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<User> Users { get; }
    DbSet<Session> Sessions { get; }
    DbSet<Tag> Tags { get; }
    DbSet<SessionTag> SessionTags { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
