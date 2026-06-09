using System.Reflection;
using CodeTracker.Application.Common.Interfaces;
using CodeTracker.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CodeTracker.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Session> Sessions => Set<Session>();
    public DbSet<Tag> Tags => Set<Tag>();
    public DbSet<SessionTag> SessionTags => Set<SessionTag>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}
