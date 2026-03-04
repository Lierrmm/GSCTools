using Gsc.Language.Syntax;

namespace Gsc.Linter.Model;


public class FunctionNode
{
    public string Name { get; set; } = string.Empty;
    public string NormalizedName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public bool IsBuiltIn { get; set; }
    public bool IsDeclared { get; set; }
    public List<CallInfo> Calls { get; set; } = [];
}
