
using Gsc.Language.Helpers;
using Gsc.Language.Syntax;

namespace Gsc.Linter.Analysis;

public class ReachabilityAnalyzer
{
    public HashSet<string> ComputeReachable(
        Dictionary<string, List<CallInfo>> calls,
        IEnumerable<string> roots)
    {
        var reachable = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        void Visit(string raw)
        {
            var key = Normalizer.NormalizeKey(raw);

            if (!reachable.Add(key))
                return;

            if (!calls.TryGetValue(key, out var outgoing))
                return;

            foreach (var call in outgoing)
            {
                if (string.IsNullOrWhiteSpace(call.Name))
                    continue;

                Visit(call.Name);
            }
        }

        foreach (var root in roots)
            Visit(root);

        return reachable;
    }
}
