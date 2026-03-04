using Antlr4.Runtime;
using Gsc.Language;
using Gsc.Language.Helpers;
using Gsc.Language.Parsing;
using Gsc.Language.Syntax;
using Gsc.Linter.Model;

namespace Gsc.Linter.Parsing;

public class ProjectLoader
{
    public ScriptProject LoadProject(string directory)
    {
        var project = new ScriptProject();

        foreach (var file in Directory.GetFiles(directory, "*.gsc", SearchOption.AllDirectories))
            LoadFileIntoProject(file, project);

        return project;
    }

    private void LoadFileIntoProject(string filePath, ScriptProject project)
    {
        string source = File.ReadAllText(filePath);

        var input = new AntlrInputStream(source);
        var lexer = new GscLexer(input);
        var tokens = new CommonTokenStream(lexer);
        var parser = new GscParser(tokens);
        var errorListener = new GscErrorListener(source);

        parser.RemoveErrorListeners();
        parser.AddErrorListener(errorListener);

        var tree = parser.script();

        if (errorListener.Errors.Count != 0)
        {
            Console.WriteLine($"Errors in file: {filePath}");
            foreach (var err in errorListener.Errors)
                Console.WriteLine(err);
        }

        var visitor = new GscFunctionVisitor();
        visitor.Visit(tree);

        foreach (var func in visitor.Result.Functions)
        {
            string rawName = func.Name;      // "maps\af_caves::main"
            string key = Normalizer.NormalizeKey(rawName);

            var node = new FunctionNode
            {
                Name = rawName,
                NormalizedName = key,
                FilePath = filePath,
                IsDeclared = true,
                IsBuiltIn = false,
            Calls = [.. func.Calls
                    .Select(c =>
                    {
                        var normalizedFull = Normalizer.NormalizeKey(c.Name);
                        var simple = Normalizer.GetFunctionName(normalizedFull);

                        return new CallInfo
                        {
                            Name = c.IsBuiltin ? simple : normalizedFull,
                            ArgCount = c.ArgCount,
                            IsBuiltin = c.IsBuiltin
                        };
                    })]
            };

            project.AllFunctions[key] = node;
            project.Calls[key] = node.Calls;

            // populate simple name index for fast fallback resolution
            var simple = Normalizer.GetFunctionName(key);
            if (!project.SimpleNameIndex.TryGetValue(simple, out var list))
            {
                list = new List<string>();
                project.SimpleNameIndex[simple] = list;
            }
            list.Add(key);
        }
    }
}
