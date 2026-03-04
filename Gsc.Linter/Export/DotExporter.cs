using Gsc.Linter.Model;

namespace Gsc.Linter.Export;

public class DotExporter
{
    public string Export(ScriptProject project, HashSet<string> reachable)
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine("digraph gsc {");
        sb.AppendLine("    rankdir=LR;");

        foreach (var (from, calls) in project.Calls)
        {
            if (!reachable.Contains(from))
                continue;

            sb.AppendLine($"    \"{from}\";");

            foreach (var call in calls)
            {
                var target = call.Name;

                if (!reachable.Contains(target))
                    continue;

                sb.AppendLine($"    \"{from}\" -> \"{target}\";");
            }
        }

        sb.AppendLine("}");
        return sb.ToString();
    }
}
