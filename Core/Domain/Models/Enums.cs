namespace I4Terst.Core.Domain.Models;

public enum MetricType
{
    Undefined,
    Temperature,
    Pressure,
    Vibration
}

public enum AlarmType
{
    Undefined,
    Acceptable,
    Unacceptable,
    NeedsReview
}
