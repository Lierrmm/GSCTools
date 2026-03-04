namespace Gsc.Language.Syntax;

public class CallInfo
{
    public string Name { get; set; } = "";
    public int ArgCount { get; set; }
    public bool IsBuiltin { get; set; }
}

public class FunctionInfo(string name)
{
    public string Name { get; } = name;
    public List<CallInfo> Calls { get; } = [];
}
