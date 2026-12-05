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
        
        Rules = rules.Where(x =>
            x.Enabled
            && x.Metric != MetricType.Undefined
            && (x.Max > 0 || x.Min > 0)  
        ).ToList();
    }

    public RuleHandler GetPipeline()
    {
        RuleHandler first = null;
        RuleHandler current = null;

        foreach (var rule in Rules)
        {
            var handler = new CheckRule(rule);

            if (first == null)
                first = handler;
            else
                current.SetNext(handler);

            current = handler;
        }

        return first;
    }

}
