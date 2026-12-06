using I4Test.Core.Domain;
using I4Test.Core.Domain.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.Data;
using System.Text.Json;

namespace I4Test.Infrastructure;

public class SensorRecordWrite(AppContexts context) : ISensorRecordWrite
{
    readonly AppContexts _context = context;

    public async Task<Result> AddReadings(List<SensorRecord> items, CancellationToken cancellationToken = default)
    {
        if (items == null || items.Count == 0)
            return Result.Successful();

        try
        {
            var json = JsonSerializer.Serialize(items);
            Console.WriteLine(json);
            var connection = _context.Database.GetDbConnection();

            await using var command = connection.CreateCommand();

            command.CommandText = "dbo.AddSensorReadings";
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add(new SqlParameter(
                "@Json",
                SqlDbType.NVarChar,
                -1)
            {
                Value = json
            });

            if (connection.State != ConnectionState.Open)
                await connection.OpenAsync(cancellationToken);

            await command.ExecuteNonQueryAsync(cancellationToken);

            return Result.Successful();
        }
        catch (Exception ex)
        {
            return Result.Failure($"Add Readings Exception: {ex.Message}");
        }
    }

    public async Task<Result> SaveProcessingResults(
        ReadingsProcessingReport readingsProcessingReport,
        List<RuleResult> ruleResults,
        List<Alarm> alarms,
        CancellationToken cancellationToken = default)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var connection = _context.Database.GetDbConnection();

            if (ruleResults.Count == 0)
                return Result.Successful();


            var json = JsonSerializer.Serialize(ruleResults);

            await using var command = connection.CreateCommand();

            command.CommandText = "dbo.AddRuleResults";
            command.CommandType = CommandType.StoredProcedure;
            command.Transaction = transaction.GetDbTransaction();

            command.Parameters.Add(new SqlParameter(
                "@Json",
                SqlDbType.NVarChar,
                -1)
            {
                Value = json
            });

            await command.ExecuteNonQueryAsync(cancellationToken);


            if (alarms.Count > 0)
            {
                await _context.Set<Alarm>().AddRangeAsync(alarms, cancellationToken);

                await _context.SaveChangesAsync(cancellationToken);
            }

            _context.Set<ReadingsProcessingReport>().Add(readingsProcessingReport);
            await _context.SaveChangesAsync(cancellationToken);

            await UpdateAcceptance(ruleResults, cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            return Result.Successful();
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);

            return Result.Failure($"Save Processing Results Exception: {ex.Message}");
        }
    }

    private async Task UpdateAcceptance(List<RuleResult> ruleResults, CancellationToken cancellationToken)
    {
        var currentBatchReadingIds = ruleResults.Select(r => r.ReadingId).Distinct().ToList();

        if (currentBatchReadingIds.Count > 0)
        {
            await _context.Set<SensorRecord>()
                .Where(x => x.Accept == AcceptType.Undefined
                         && !currentBatchReadingIds.Contains(x.Id))
                .ExecuteUpdateAsync(
                    s => s.SetProperty(x => x.Accept, AcceptType.Accepted),
                    cancellationToken);

            await _context.Set<SensorRecord>()
                .Where(x => x.Accept == AcceptType.Undefined
                         && currentBatchReadingIds.Contains(x.Id))
                .ExecuteUpdateAsync(
                    s => s.SetProperty(x => x.Accept, AcceptType.Unaaccepted),
                    cancellationToken);
        }

        await _context.Set<SensorRecord>()
            .Where(x => !x.Processing)
            .ExecuteUpdateAsync(
                s => s.SetProperty(x => x.Processing, true),
                cancellationToken);
    }
}
