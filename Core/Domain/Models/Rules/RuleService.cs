using System.Data;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace I4Terst.Core.Domain.Models;

public class RuleService
{
    public List<Rule> Rules { get; }

    public RuleService(string json)
    {
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        options.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase));
        var rules = JsonSerializer.Deserialize<List<Rule>>(json, options);

        Rules = rules.Where(x => x.Enabled && x.Metric != MetricType.Undefined).ToList();
    }
}
