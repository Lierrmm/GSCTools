using Gsc.Language.Helpers;
using Gsc.Language.Syntax;

namespace Gsc.Language.Parsing;

public class GscFunctionVisitor : GscParserBaseVisitor<object>
{
    private readonly ScriptInfo _script = new();
    private FunctionInfo? _currentFunction;

    public ScriptInfo Result => _script;

    public override object VisitPreprocessorInclude(GscParser.PreprocessorIncludeContext context)
    {
        var text = context.includePath().GetText();
        if (!string.IsNullOrEmpty(text))
            _script.Includes.Add(text);

        return base.VisitPreprocessorInclude(context);
    }

    public static readonly HashSet<string> Keywords = new(StringComparer.OrdinalIgnoreCase)
    {
        "self",
        "level",
        "game",
        "return",
        "new",
        "undefined"
    };

    private static readonly HashSet<string> CoreBuiltins = new(StringComparer.OrdinalIgnoreCase)
    {
        "wait",
        "waitframe",
        "waittill",
        "waittillmatch",
        "waittill_any",
        "waittill_any_timeout",
        "waittill_any_return",
        "waittill_multiple",
        "waittill_either",
        "waittill_notify_or_timeout",
        "endon",
        "notify",
        "thread",
        "isdefined"
    };

    private static readonly HashSet<string> FlagBuiltins = new(StringComparer.OrdinalIgnoreCase)
    {
        "flag_init",
        "flag_set",
        "flag_clear",
        "flag_wait",
        "flag_waitopen",
        "flag_wait_any",
        "flag_wait_any_return",
        "flag_wait_all",
        "flag_wait_either",
        "flag_wait_or_timeout",
        "flag_assert",
        "flag_waitopen_or_timeout"
    };

    private static readonly HashSet<string> ArrayBuiltins = new(StringComparer.OrdinalIgnoreCase)
    {
        "array_thread",
        "array_call",
        "array_levelcall",
        "array_combine",
        "array_remove",
        "array_remove_array",
        "array_removeundefined",
        "remove_undefined_from_array",
        "add_to_array",
        "array_levelthread"
    };

    private static readonly HashSet<string> MathBuiltins = new(StringComparer.OrdinalIgnoreCase)
    {
        "random",
        "randomvector",
        "randomvectorrange",
        "ceil",
        "floor",
        "sqrt",
        "squared",
        "min",
        "max",
        "clamp",
        "flat_angle",
        "flat_origin",
        "angleclamp180",
        "vectortoyaw",
        "cap_value",
        "averagepoint",
        "averagenormal",
        "abs"
    };

    public static readonly HashSet<string> Builtins =
        CoreBuiltins
            .Concat(FlagBuiltins)
            .Concat(ArrayBuiltins)
            .Concat(MathBuiltins)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

    public override object VisitFunctionDecl(GscParser.FunctionDeclContext context)
    {
        var simple = context.qualifiedName().GetText();
        _currentFunction = new FunctionInfo(Normalizer.NormalizeKey(simple));
        _script.Functions.Add(_currentFunction);

        return base.VisitFunctionDecl(context);
    }

    public override object VisitNormalCall(GscParser.NormalCallContext context)
    {
        if (_currentFunction == null)
            return base.VisitNormalCall(context);

        string rawTarget;

        if (context.caller != null && !string.IsNullOrEmpty(context.caller.GetText()))
        {
            // maps\af_caves_fx::main()
            rawTarget = $"{context.caller.GetText()}::{context.funcName.Text}";
        }
        else
        {
            // steamroom_gate_setup()
            rawTarget = context.funcName.Text;
        }

        var simple = Normalizer.NormalizeKey(rawTarget);
        simple = Normalizer.GetFunctionName(simple);

        if (Keywords.Contains(simple))
            return base.VisitNormalCall(context);

        bool isBuiltin = Builtins.Contains(simple);

        int argCount = context.argumentList()?.expression().Length ?? 0;

        _currentFunction.Calls.Add(new CallInfo
        {
            Name = rawTarget,
            ArgCount = argCount,
            IsBuiltin = isBuiltin
        });

        return base.VisitNormalCall(context);
    }

    public override object VisitBarePointer(GscParser.BarePointerContext context)
    {
        if (_currentFunction == null)
            return base.VisitBarePointer(context);

        string simpleName = context.funcName.Text;               // "price_rope_hookup"
        string rawTarget;

        // If the grammar provided a path (qualifiedName) before the SCOPE token, use it.
        // Otherwise, this is a same-file bare pointer and we qualify with the file namespace.
        if (context.path != null && !string.IsNullOrEmpty(context.path.GetText()))
        {
            rawTarget = $"{context.path.GetText()}::{simpleName}";
        }
        else
        {
            rawTarget = simpleName;       // "maps\\af_caves::price_rope_hookup"
        }

        var simple = Normalizer.NormalizeKey(rawTarget);
        simple = Normalizer.GetFunctionName(simple);

        if (Keywords.Contains(simple))
            return base.VisitBarePointer(context);

        bool isBuiltin = Builtins.Contains(simple);

        _currentFunction.Calls.Add(new CallInfo
        {
            Name = rawTarget,
            ArgCount = 0,
            IsBuiltin = isBuiltin
        });

        return base.VisitBarePointer(context);
    }
}