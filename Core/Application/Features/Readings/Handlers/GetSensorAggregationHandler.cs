using I4Test.Core.Application.Helper;
using I4Test.Core.Domain;
using I4Test.Core.Domain.Models;
using MediatR;
using System.Data.Common;

namespace I4Test.Core.Application;

public class GetSensorAggregationHandler
    : IRequestHandler<GetSensorAggregationQuery, Result<ListAggregation>>
{

    private readonly ISensorRecordRead _read;
    public GetSensorAggregationHandler(ISensorRecordRead read)
        => _read = read;

    public async Task<Result<ListAggregation>> Handle(
        GetSensorAggregationQuery model,
        CancellationToken cancellationToken)
    {

        if (model.BucketSize <= 0)
            return Result<ListAggregation>.Failure("model.BucketSize <= 0");
        if (model.From >= model.To)
            return Result<ListAggregation>.Failure("model.From >= model.To");
        if (string.IsNullOrEmpty(model.DeviceId))
            return Result<ListAggregation>.Failure("DeviceId null");
        if (model.Metric == MetricType.Undefined)
            return Result<ListAggregation>.Failure("MetricType Undefined");

        return await _read.ListAggregation(model);
    }
}
