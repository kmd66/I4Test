using I4Test.Core.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace I4Test.Infrastructure;

public class ReadingsProcessingReportConfiguration : IEntityTypeConfiguration<ReadingsProcessingReport>
{
    public void Configure(EntityTypeBuilder<ReadingsProcessingReport> builder)
    {
        builder.HasKey(x => x.Id);
    }
}

