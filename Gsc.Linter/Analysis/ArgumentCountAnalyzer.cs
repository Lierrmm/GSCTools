using Gsc.Linter.BuiltIns;
using Gsc.Linter.Model;

namespace Gsc.Linter.Analysis;

public class ArgumentCountAnalyzer
{
    public class ArgumentCountIssue
    {
        public string FunctionName { get; set; } = "";
        public string Caller { get; set; } = "";
        public string FilePath { get; set; } = "";
        public int Provided { get; set; }
        public int Min { get; set; }
        public int Max { get; set; }
    }

    public List<ArgumentCountIssue> Analyze(
        ScriptProject project,
        BuiltInRegistry builtIns)
    {
        var issues = new List<ArgumentCountIssue>();

        foreach (var fn in project.AllFunctions.Values)
        {
            foreach (var call in fn.Calls)
            {
                if (!builtIns.Functions.TryGetValue(call.Name, out var builtin))
                    continue;

                int minArgs = builtin.Args.Count(a => a.Required);
                int maxArgs = builtin.Args.Count;

                if (call.ArgCount < minArgs || call.ArgCount > maxArgs)
                {
                    issues.Add(new ArgumentCountIssue
                    {
                        FunctionName = call.Name,
                        Caller = fn.Name,
                        FilePath = fn.FilePath,
                        Provided = call.ArgCount,
                        Min = minArgs,
                        Max = maxArgs
                    });
                }
            }
        }

        return issues;
    }
}
