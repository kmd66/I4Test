using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace I4Test.Core.Domain.Models;

public class SensorList
{
    public List<SensorRecord> Items { get; private set; }

    public int ParsedReadings { get; private set; }
    public int TotalLines { get; private set; }
    public int InvalidItems { get; private set; }
    public int DuplicateItems { get; private set; }

    public void SetList(string json)
    {
        ParsedReadings = 0;
        TotalLines = 0;

        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        options.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase));

        var list = new List<SensorRecord>();

        using var reader = new StringReader(json);
        string line;
        while ((line = reader.ReadLine()) is not null)
        {
            TotalLines++;
            try
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                ParsedReadings++;

                var record = JsonSerializer.Deserialize<SensorRecord>(line, options);
                if (record is null) continue;

                record.Id = GenerateId(record);
                list.Add(record);
            }
            catch (Exception ex) { }
        }



        Items = list;

        Filter();
    }

    public void ReSetList()
    {
        Items = [];
    }

    public Guid GenerateId(SensorRecord record)
    {
        var input = $"{record.DeviceId}|{record.Metric}|{record.Ts:O}|{record.Seq}";

        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(input));

        return new Guid(hash[..16]);
    }

    public void Filter()
    {
        var totalItem = Items.Count;
        Items = Items.Where(x =>
            x.Metric != MetricType.Undefined
            && !string.IsNullOrEmpty(x.DeviceId)
            && x.Ts != DateTime.MinValue
            && x.Seq > 0
        ).ToList();

        Items = Items.Where(x => x.Metric != MetricType.Vibration || x.Value > 0).ToList();
        InvalidItems = totalItem - Items.Count;

        var countBeforeDistinct = Items.Count;
        Items = Items.OrderBy(x => x.Ts).ThenBy(x => x.Metric).ThenBy(x => x.DeviceId)
            .DistinctBy(x => x.Id).ToList();
        DuplicateItems = countBeforeDistinct - Items.Count;

    }
}
