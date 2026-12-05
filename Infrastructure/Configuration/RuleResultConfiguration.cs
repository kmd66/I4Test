using I4Test.Core.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace I4Test.Infrastructure;

public class RuleResultConfiguration : IEntityTypeConfiguration<RuleResult>
{
    public void Configure(EntityTypeBuilder<RuleResult> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.RuleId).IsRequired().HasMaxLength(100);

        builder.HasOne<SensorRecord>().WithMany().HasForeignKey(x => x.ReadingId).OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new
        {
            x.ReadingId,
            x.RuleId
        }).IsUnique();
    }
}
