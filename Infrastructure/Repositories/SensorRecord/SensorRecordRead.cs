using Dapper;
using I4Test.Core.Domain;
using I4Test.Core.Domain.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Identity.Client;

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

    public async Task<Result<ListAggregation>> ListAggregation(GetSensorAggregationQuery model, CancellationToken cancellationToken = default)
    {
        try
        {
            using (var connection = new SqlConnection(AppSetings.ReadConnection))
            {
                var p = new DynamicParameters();

                var query = p.CreateQuery(
                    "dbo.GetSensorAggregation",
                    cancellationToken: cancellationToken
                );
                p.Add("@DeviceId", model.DeviceId);
                p.Add("@Metric", model.Metric);
                p.Add("@From", model.From);
                p.Add("@To", model.To);
                p.Add("@BucketSize", model.BucketSize);

                var result = await connection.QueryAsync<Aggregation>(query);

                return Result<ListAggregation>.Successful(new(result.ToList()));
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Brand Get Exception {ex.Message}");
        }
    }
}
