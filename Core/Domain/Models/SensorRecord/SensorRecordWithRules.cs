
namespace I4Test.Core.Domain.Models;

public class SensorRecordWithRules : SensorRecord
{
    public int Index { get; set; }
    public List<AlarmWithRules> Alarms { get; set; } = [];
}

public class ListRecordWithRules(List<SensorRecordWithRules> list) 
{
    public List<SensorRecordWithRules> List { get; set; } = list;
}

