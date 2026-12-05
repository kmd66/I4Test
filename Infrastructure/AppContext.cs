using I4Terst.Core.Domain;
using Microsoft.EntityFrameworkCore;

namespace I4Terst.Infrastructure;

public class I4Context : DbContext
{
    public I4Context(DbContextOptions<I4Context> options) : base(options)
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
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(I4Context).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
