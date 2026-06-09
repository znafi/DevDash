using CodeTracker.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CodeTracker.Infrastructure.Persistence.Configurations;

public class SessionConfiguration : IEntityTypeConfiguration<Session>
{
    public void Configure(EntityTypeBuilder<Session> builder)
    {
        builder.ToTable("Sessions");
        builder.HasKey(s => s.Id);

        builder.Property(s => s.Title).IsRequired().HasMaxLength(200);
        builder.Property(s => s.Notes).HasMaxLength(2000);
        builder.Property(s => s.StartedAtUtc).IsRequired();
        builder.Property(s => s.EndedAtUtc).IsRequired();

        builder.Ignore(s => s.DurationMinutes);

        builder.HasIndex(s => new { s.UserId, s.StartedAtUtc });
    }
}
