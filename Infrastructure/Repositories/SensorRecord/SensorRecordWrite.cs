using I4Test.Core.Domain;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;

namespace I4Test.Infrastructure;

public class SensorRecordWrite(AppContexts context) : ISensorRecordWrite
{
    readonly AppContexts _context = context;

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

    public async Task<Result> AddAlarms(CancellationToken cancellationToken = default)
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
