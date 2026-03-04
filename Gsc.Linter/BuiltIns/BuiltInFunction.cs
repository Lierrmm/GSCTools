namespace Gsc.Linter.BuiltIns;

public class BuiltInFunction
{
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public string Summary { get; set; } = "";
    public List<BuiltInArgument> Args { get; set; } = new();
    public string Target { get; set; } = "";
}
