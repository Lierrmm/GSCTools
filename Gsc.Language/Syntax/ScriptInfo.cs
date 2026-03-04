namespace Gsc.Language.Syntax;

public class ScriptInfo
{
    public List<FunctionInfo> Functions { get; } = new();
    // List of include paths (as they appear in the source) for this script file
    public List<string> Includes { get; } = new();
}
