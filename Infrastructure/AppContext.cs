using I4Test.Core.Domain;
using I4Test.Core.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace I4Test.Infrastructure;

public class AppContexts : DbContext
{
    public AppContexts(DbContextOptions<AppContexts> options) : base(options)
    {
    }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(AppSetings.WriteConnection, sql =>
            {
                sql.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery);
            });
            optionsBuilder.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new SensorRecordConfiguration());
        modelBuilder.ApplyConfiguration(new RuleResultConfiguration());
        modelBuilder.ApplyConfiguration(new AlarmConfiguration());
        modelBuilder.ApplyConfiguration(new ReadingsProcessingReportConfiguration());
        base.OnModelCreating(modelBuilder);
    }


    public DbSet<SensorRecord> SensorRecords { get; set; }
    public DbSet<RuleResult> RuleResults { get; set; }
    public DbSet<Alarm> Alarms { get; set; }
    public DbSet<ReadingsProcessingReport> ReadingsProcessingReports { get; set; }
}
