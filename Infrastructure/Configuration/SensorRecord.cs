using I4Test.Core.Domain;
using I4Test.Core.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace I4Test.Infrastructure;

public class SensorRecordConfiguration : IEntityTypeConfiguration<SensorRecord>
{
    public void Configure(EntityTypeBuilder<SensorRecord> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.DeviceId).IsRequired().HasMaxLength(100);

        builder.Property(x => x.Metric).IsRequired().HasMaxLength(100);

        builder.Property(x => x.Ts).IsRequired();

        builder.Property(x => x.Value).IsRequired();

        builder.Property(x => x.Seq).IsRequired();

        builder.Property(x => x.Accept).HasDefaultValue(AcceptType.Undefined);

        builder.HasIndex(x => new
        {
            x.DeviceId,
            x.Metric,
            x.Ts,
            x.Seq
        }).IsUnique();
    }
}
