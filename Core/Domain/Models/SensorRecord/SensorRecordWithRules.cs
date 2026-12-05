
namespace I4Terst.Core.Domain.Models;

public class SensorRecordWithRules : SensorRecord
{
    public List<AlarmWithRules> Alarms { get; set; }
}

