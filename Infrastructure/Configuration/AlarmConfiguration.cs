using I4Test.Core.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace I4Test.Infrastructure;

public class AlarmConfiguration : IEntityTypeConfiguration<Alarm>
{
    public void Configure(EntityTypeBuilder<Alarm> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.RuleId).IsRequired().HasMaxLength(100);

        builder.Property(x => x.DeviceId).IsRequired().HasMaxLength(100);

        builder.Property(x => x.StartTs).IsRequired();

        builder.Property(x => x.EndTs).IsRequired();

        builder.Property(x => x.PeakValue);

        builder.Property(x => x.CreatedAt).IsRequired();
    }
}

