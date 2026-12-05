using I4Test.Core.Domain;
using I4Test.Core.Domain.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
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

    public async Task<Result> AddRuleResults(CancellationToken cancellationToken = default)
    {
        try
        {

            return Result.Successful();
        }
        catch (Exception ex)
        {
            return Result.Failure($"Brand Add Exception {ex.Message}");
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
            return Result.Failure($"Brand Add Exception {ex.Message}");
        }
    }
}
