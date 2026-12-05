using Dapper;
using I4Terst.Core.Domain;
using I4Terst.Core.Domain.Models;
using Microsoft.Data.SqlClient;

namespace I4Terst.Infrastructure;

public class SensorRecordRead: ISensorRecordRead
{

    public async Task<Result<ListRecordWithRules>> ListUnprocessedReadings(CancellationToken cancellationToken = default)
    {
        try
        {
            using (var connection = new SqlConnection(AppSetings.ReadConnection))
            {
            }
            return Result<ListRecordWithRules>.Successful();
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
            return Result<ListAggregation>.Successful();
        }
        catch (Exception ex)
        {
            throw new Exception($"Brand Get Exception {ex.Message}");
        }
    }
}
