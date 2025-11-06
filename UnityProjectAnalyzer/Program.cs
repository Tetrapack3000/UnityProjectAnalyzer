using UnityProjectAnalyzer;
using UnityProjectAnalyzer.Utils;

if (args.Length != 2)
{
    Console.WriteLine("Usage: UnityProjectAnalyzer.exe <unity_project_path> <output_folder_path>");
    return;
}

string projectPath = Path.GetFullPath(args[0]);
string outputPath = Path.GetFullPath(args[1]);

Logger.Info($"Unity Project Analyzer started");
Logger.Info($"Project path: {projectPath}");
Logger.Info($"Output path: {outputPath}");

Directory.CreateDirectory(outputPath);

var sceneFiles = Directory.GetFiles(projectPath, "*.unity", SearchOption.AllDirectories);
var scriptFiles = Directory.GetFiles(projectPath, "*.cs", SearchOption.AllDirectories);

Logger.Info($"Found {sceneFiles.Length} scene(s) and {scriptFiles.Length} script(s).");

// --- Parse Scenes in Parallel ---
Parallel.ForEach(sceneFiles, sceneFile =>
{
    try
    {
        var sceneName = Path.GetFileName(sceneFile);
        Logger.Info($"Parsing scene {sceneName}...");
        var dump = SceneParser.ParseScene(sceneFile);
        var dumpFile = Path.Combine(outputPath, $"{sceneName}.dump");
        File.WriteAllText(dumpFile, dump);
        Logger.Success($"Dump written: {dumpFile}");
    }
    catch (Exception ex)
    {
        Logger.Error($"Failed to parse {sceneFile}: {ex.Message}");
    }
});

// --- Analyze Scripts ---
Logger.Info("Analyzing scripts...");
var unusedScripts = ScriptAnalyzer.FindUnusedScripts(projectPath, sceneFiles, scriptFiles);
string csvFile = Path.Combine(outputPath, "UnusedScripts.csv");
File.WriteAllText(csvFile, string.Join(Environment.NewLine, unusedScripts));
Logger.Success($"UnusedScripts.csv written: {csvFile}");

Logger.Info("All done!");
