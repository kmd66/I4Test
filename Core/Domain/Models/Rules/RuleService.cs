using System.Data;
using System.Text.Json;

namespace I4Terst.Core.Domain.Models;

public class RuleService
{
    public List<Rule> Rules { get; }

    public RuleService(String json)
    {
        var rules = JsonSerializer.Deserialize<List<Rule>>(
            json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        ) ?? [];

        Rules = rules.Where(x => x.Enabled).ToList();
    }
}
