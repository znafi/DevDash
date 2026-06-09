using CodeTracker.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CodeTracker.Infrastructure.Persistence.Configurations;

public class SessionTagConfiguration : IEntityTypeConfiguration<SessionTag>
{
    public void Configure(EntityTypeBuilder<SessionTag> builder)
    {
        builder.ToTable("SessionTags");
        builder.HasKey(st => new { st.SessionId, st.TagId });

        builder.HasOne(st => st.Session)
            .WithMany(s => s.SessionTags)
            .HasForeignKey(st => st.SessionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(st => st.Tag)
            .WithMany(t => t.SessionTags)
            .HasForeignKey(st => st.TagId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
