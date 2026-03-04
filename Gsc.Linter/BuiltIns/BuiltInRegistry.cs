using Gsc.Language.Helpers;
using Newtonsoft.Json;

namespace Gsc.Linter.BuiltIns;

public class BuiltInRegistry
{
    public Dictionary<string, BuiltInFunction> Functions { get; }
    public HashSet<string> Names { get; }

    public BuiltInRegistry(string jsonPath)
    {
        var list = JsonConvert.DeserializeObject<List<BuiltInFunction>>(
            File.ReadAllText(jsonPath)
        ) ?? [];

        Functions = [];
        Names = [];

        foreach (var fn in list)
        {
            string normalized = Normalizer.NormalizeKey(fn.Name);

            fn.Name = normalized;

            Functions[normalized] = fn;
            Names.Add(normalized);
        }
    }
}
