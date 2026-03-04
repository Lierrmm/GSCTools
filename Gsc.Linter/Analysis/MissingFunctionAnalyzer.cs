using Gsc.Language.Syntax;
using Gsc.Language.Helpers;
using Gsc.Linter.Model;
using Gsc.Linter.BuiltIns;

namespace Gsc.Linter.Analysis;

public class MissingFunctionAnalyzer
{
    public IEnumerable<(CallInfo Call, FunctionNode Caller)> FindMissing(ScriptProject project, BuiltInRegistry? builtIns, HashSet<string> externalNamespaces)
    {
        foreach (var (callerKey, calls) in project.Calls)
        {
            if (!project.AllFunctions.TryGetValue(callerKey, out var caller))
                continue;

            foreach (var call in calls)
            {
                if (call.IsBuiltin)
                    continue;

                // If the call matches a builtin from the registry, skip it.
                // Calls may be stored as full qualified names (e.g. "maps\\file::name") or as simple names.
                if (builtIns != null)
                {
                    var normalized = Normalizer.NormalizeKey(call.Name);
                    var simple = Normalizer.GetFunctionName(normalized);

                    if (builtIns.Names.Contains(call.Name) || builtIns.Names.Contains(normalized) || builtIns.Names.Contains(simple))
                        continue;
                }

                var normalizedCall = Normalizer.NormalizeKey(call.Name);
                normalizedCall = Normalizer.GetFunctionName(normalizedCall);
                if (!project.AllFunctions.ContainsKey(normalizedCall))
                {
                    // Fallback: use the project's SimpleNameIndex for fast lookup by simple name.
                    var simple = Normalizer.GetFunctionName(normalizedCall);

                    if (project.SimpleNameIndex != null && project.SimpleNameIndex.TryGetValue(simple, out var matches))
                    {
                        if (matches.Count == 1)
                            continue;

                        // prefer same-file declaration when ambiguous
                        var sameFileMatch = matches.FirstOrDefault(m => project.AllFunctions.TryGetValue(m, out var fn) && fn.FilePath == caller.FilePath);
                        if (!string.IsNullOrEmpty(sameFileMatch))
                            continue;

                        // ambiguous (multiple matches in different files) -> report missing
                        yield return (call, caller);
                        continue;
                    }

                    // No entries for that simple name -> missing

                    yield return (call, caller);
                    continue;
                }
            }
        }
    }
}
