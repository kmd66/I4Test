
namespace I4Test.Core.Domain.Models;

public class SensorRecordWithRules : SensorRecord
{
    public List<AlarmWithRules> Alarms { get; set; }
}

public class ListRecordWithRules : SensorRecord
{
    public List<SensorRecordWithRules> List { get; set; } = [];
}

