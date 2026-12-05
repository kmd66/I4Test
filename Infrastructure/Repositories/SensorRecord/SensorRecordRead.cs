using Dapper;
using I4Test.Core.Domain;
using I4Test.Core.Domain.Models;
using Microsoft.Data.SqlClient;

namespace I4Test.Infrastructure;

public class SensorRecordRead: ISensorRecordRead
{
    public async Task<Result<ListRecordWithRules>> ListUnprocessedReadings(CancellationToken cancellationToken = default)
    {
        try
        {
            using (var connection = new SqlConnection(AppSetings.ReadConnection))
            {
                var p = new DynamicParameters();

                var query = p.CreateQuery(
                    "dbo.ListUnprocessedReadings",
                    cancellationToken: cancellationToken
                );

                var result = await connection.QueryAsync<SensorRecordWithRules>(query);

                return Result<ListRecordWithRules>.Successful(new(result.ToList()));
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Brand Get Exception {ex.Message}");
        }
    }

    public async Task<Result<ListAggregation>> ListAggregation(CancellationToken cancellationToken = default)
    {
        try
        {
            using (var connection = new SqlConnection(AppSetings.ReadConnection))
            {
            }
            return Result<ListAggregation>.Successful(null);
        }
        catch (Exception ex)
        {
            return Result<ListAggregation>.Failure($"Brand Get Exception {ex.Message}");
        }
    }
}
