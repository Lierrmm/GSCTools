using Gsc.Language.Syntax;

namespace Gsc.Linter.Model;

public class ScriptProject
{
    public Dictionary<string, FunctionNode> AllFunctions { get; set; } = [];
    public Dictionary<string, List<CallInfo>> Calls { get; set; } = [];
    public Dictionary<string, List<string>> SimpleNameIndex { get; set; } = [];
}
