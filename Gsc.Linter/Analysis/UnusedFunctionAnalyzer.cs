using Gsc.Language.Helpers;
using Gsc.Linter.Model;

namespace Gsc.Linter.Analysis;

public class UnusedFunctionAnalyzer
{
    public IEnumerable<FunctionNode> FindUnused(ScriptProject project, HashSet<string> reachable)
    {
        foreach (var fn in project.AllFunctions.Values)
        {
            if (!fn.IsDeclared)
                continue;

            if (fn.IsBuiltIn)
                continue;

            var key = !string.IsNullOrWhiteSpace(fn.NormalizedName) ? fn.NormalizedName : Normalizer.NormalizeKey(fn.Name);

            if (!reachable.Contains(key))
                yield return fn;
        }
    }
}
