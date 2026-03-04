namespace Gsc.Linter.Model;

public class ScriptFile
{
    public string Path { get; set; } = "";
    public List<FunctionNode> Functions { get; set; } = new();
}
