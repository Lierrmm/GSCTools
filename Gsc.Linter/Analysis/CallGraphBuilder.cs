using Gsc.Language.Helpers;
using Gsc.Linter.BuiltIns;
using Gsc.Linter.Model;

public class CallGraphBuilder
{
    public static void Build(ScriptProject project, BuiltInRegistry builtIns)
    {
        // Normalize declared function keys
        var declaredKeys = project.AllFunctions.Values
            .Select(fn => Normalizer.NormalizeKey(fn.Name))
            .ToList();

        // Ensure every declared function has an entry
        foreach (var key in declaredKeys)
        {
            if (!project.Calls.ContainsKey(key))
                project.Calls[key] = [];
        }

        // Clear any pre-populated call lists so we build a single canonical edge list
        foreach (var key in declaredKeys)
        {
            project.Calls[key] = [];
        }

        // Snapshot all calls BEFORE building edges
        var allCalls = project.AllFunctions.Values
            .Select(fn => (From: Normalizer.NormalizeKey(fn.Name), Calls: fn.Calls.ToList()))
            .ToList();

        
        // Build edges safely
        foreach (var (From, Calls) in allCalls)
        {
            var fromKey = From;

            foreach (var call in Calls)
            {
                var target = Normalizer.NormalizeKey(call.Name);

                if (call.IsBuiltin) continue;

                if (!project.Calls.ContainsKey(target))
                    project.Calls[target] = [];

                // Avoid adding duplicate edges (same target) for the same caller
                var existing = project.Calls[fromKey];
                var callTargetNormalized = Normalizer.NormalizeKey(call.Name);
                if (!existing.Any(c => Normalizer.NormalizeKey(c.Name) == callTargetNormalized))
                {
                    project.Calls[fromKey].Add(call);
                }
            }
        }
    }
}
