using Antlr4.Runtime;

namespace Gsc.Language.Parsing;

public class GscErrorListener : BaseErrorListener
{
    private readonly string[] _lines;
    public List<string> Errors { get; } = new();

    public GscErrorListener(string source)
    { 
        _lines = source.Replace("\r", "").Split('\n');
    }

    public override void SyntaxError(TextWriter output, IRecognizer recognizer, IToken offendingSymbol, int line, int charPositionInLine, string msg, RecognitionException e)
    {
        string codeLine = line <= _lines.Length ? _lines[line - 1] : ""; 
        Errors.Add($"Line {line}:{charPositionInLine} {msg}\n" + $" {codeLine}\n" + $" {new string(' ', charPositionInLine)}^");
    }
}
