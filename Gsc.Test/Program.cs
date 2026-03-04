using Gsc.Linter.Analysis;
using Gsc.Linter.BuiltIns;
using Gsc.Linter.Export;
using Gsc.Linter.Parsing;

Console.WriteLine("=== GSC Linter Test Runner ===");

Console.Write("Enter path to GSC script folder: ");
string? dir = Console.ReadLine();

if (string.IsNullOrWhiteSpace(dir) || !Directory.Exists(dir))
{
    Console.WriteLine("Invalid directory.");
    return;
}

// Load built-ins
var builtInsPath = Path.Combine(AppContext.BaseDirectory, "BuiltIns", "cod4_library.json");
if (!File.Exists(builtInsPath))
{
    Console.WriteLine("Missing built-ins JSON: " + builtInsPath);
    return;
}

var builtIns = new BuiltInRegistry(builtInsPath);
Console.WriteLine($"Loaded {builtIns.Names.Count} built-in functions.");

// Load project
var loader = new ProjectLoader();
var project = loader.LoadProject(dir);

Console.WriteLine($"Loaded {project.AllFunctions.Count} functions from project.");

// Build call graph
CallGraphBuilder.Build(project, builtIns);

var reachability = new ReachabilityAnalyzer();

// Define entry points
List<string> entryPoints =
[
    "main",
    "init",
    "global_init",
    "global_inits",
    "onplayerconnect",
    "onplayerspawned",
    "onplayerkilled",
    "onplayerdamage",
    "onplayerdisconnect",
    "onplayercommand",
    "callback_playerdamage_internal",
    "callback_playerkilled_internal",
    "callback_playerconnect",
    "callback_playerspawn",
    "callback_playerdisconnect",
    "callback_playermelee_internal",
    "callback_playergrenade_internal"
];

HashSet<string> externalIncludes =
[
    new(@"common_scripts\utility")
];

foreach (var fn in project.AllFunctions.Values)
{
    if (!fn.IsDeclared || fn.IsBuiltIn)
        continue;

    var simple = fn.Name.Split("::").Last();

    if (simple.Equals("main", StringComparison.OrdinalIgnoreCase) ||
        simple.Equals("init", StringComparison.OrdinalIgnoreCase))
    {
        entryPoints.Add(fn.Name);
    }
}

var reachable = reachability.ComputeReachable(project.Calls, entryPoints);

Console.WriteLine($"Reachable functions: {reachable.Count}");

// Unused function analysis - REFACTOR
var unusedAnalyzer = new UnusedFunctionAnalyzer();
var unused = unusedAnalyzer.FindUnused(project, reachable);

var outputPath = Path.Combine(AppContext.BaseDirectory, "unused_functions.txt");
using (var writer = new StreamWriter(outputPath))
{
    writer.WriteLine("Unused Functions:");
    writer.WriteLine("==================");
    writer.WriteLine();

    foreach (var fn in unused)
        writer.WriteLine($"Name: {fn.Name} - File: {fn.FilePath}");

    writer.WriteLine();
    writer.WriteLine($"Total unused: {unused.Count()}");
}

Console.WriteLine($"\nUnused functions written to: {outputPath}");

outputPath = Path.Combine(AppContext.BaseDirectory, "missing_functions.txt");
var missingAnalyzer = new MissingFunctionAnalyzer();
var missing = missingAnalyzer.FindMissing(project, builtIns, externalIncludes).ToList();

using (var writer = new StreamWriter(outputPath))
{
    writer.WriteLine("Missing Functions:");
    writer.WriteLine("==================");
    writer.WriteLine();

    foreach (var (Call, Caller) in missing)
        writer.WriteLine($"Call: {Call.Name} - Caller: {Caller.Name} - File: {Caller.FilePath}");

    writer.WriteLine();
    writer.WriteLine($"Total missing: {missing.Count}");

    writer.WriteLine();
    writer.WriteLine("Top missing callees:");
    writer.WriteLine("--------------------");
    foreach (var g in missing.GroupBy(m => m.Call.Name).OrderByDescending(g => g.Count()).Take(50))
    {
        writer.WriteLine($"{g.Key} - {g.Count()} occurrences");
    }
}

Console.WriteLine($"\nMissing functions written to: {outputPath}");

// Export DOT graph
Console.Write("\nExport DOT graph? (y/n): ");
if (Console.ReadLine()?.Trim().ToLower() == "y")
{
    var exporter = new DotExporter();

    var dot = exporter.Export(project, reachable);

    var outPath = Path.Combine(AppContext.BaseDirectory, "callgraph.dot");
    File.WriteAllText(outPath, dot);

    Console.WriteLine("DOT graph written to: " + outPath);
}

Console.WriteLine("\nDone.");
