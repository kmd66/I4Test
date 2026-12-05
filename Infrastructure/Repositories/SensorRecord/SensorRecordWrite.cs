using I4Terst.Core.Domain;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;

namespace I4Terst.Infrastructure;

public class SensorRecordWrite(I4Context context) : ISensorRecordWrite
{
    readonly I4Context _context = context;

    public async Task<Result> AddReadings(CancellationToken cancellationToken = default)
    {
        try
        {

            return Result.Successful();
        }
        catch (Exception ex)
        {
            throw new Exception($"Brand Add Exception {ex.Message}");
        }
    }

    public async Task<Result> AddRuleResults(CancellationToken cancellationToken = default)
    {
        try
        {

            return Result.Successful();
        }
        catch (Exception ex)
        {
            throw new Exception($"Brand Add Exception {ex.Message}");
        }
    }

    public async Task<Result> AddAlerts(CancellationToken cancellationToken = default)
    {
        try
        {

            return Result.Successful();
        }
        catch (Exception ex)
        {
            throw new Exception($"Brand Add Exception {ex.Message}");
        }
    }
}
