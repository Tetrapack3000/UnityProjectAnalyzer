using System.Collections.Concurrent;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis;
using UnityProjectAnalyzer.Models;
using UnityProjectAnalyzer.Utils;

namespace UnityProjectAnalyzer
{
    public static class ScriptAnalyzer
    {
        public static List<string> FindUnusedScripts(string projectPath, string[] sceneFiles, string[] scriptFiles)
        {
            var usedScripts = new ConcurrentDictionary<string, bool>(StringComparer.OrdinalIgnoreCase);

            // Step 1: Scan scene YAML for MonoBehaviour scripts
            Parallel.ForEach(sceneFiles, sceneFile =>
            {
                foreach (var line in File.ReadLines(sceneFile))
                {
                    if (line.Contains("m_Script:"))
                    {
                        var parts = line.Split(' ');
                        var guid = parts.LastOrDefault();
                        if (!string.IsNullOrEmpty(guid))
                            usedScripts.TryAdd(guid.Trim(), true);
                    }
                }
            });

            // Step 2: Parse .meta files to map GUID → script path
            var guidToScript = new ConcurrentDictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            Parallel.ForEach(scriptFiles, script =>
            {
                string metaPath = script + ".meta";
                if (File.Exists(metaPath))
                {
                    foreach (var line in File.ReadLines(metaPath))
                    {
                        if (line.TrimStart().StartsWith("guid:"))
                        {
                            var guid = line.Split(':')[1].Trim();
                            guidToScript.TryAdd(guid, script);
                            break;
                        }
                    }
                }
            });

            // Step 3: Determine unused scripts
            var unused = new ConcurrentBag<string>();
            Parallel.ForEach(guidToScript, entry =>
            {
                if (!usedScripts.ContainsKey(entry.Key))
                {
                    // Bonus #1: Verify via Roslyn whether script has serialized fields
                    if (!HasSerializedField(entry.Value))
                    {
                        unused.Add($"{Path.GetFileName(entry.Value)},{entry.Key}");
                    }
                }
            });

            return unused.OrderBy(u => u).ToList();
        }

        private static bool HasSerializedField(string scriptPath)
        {
            try
            {
                var code = File.ReadAllText(scriptPath);
                var tree = CSharpSyntaxTree.ParseText(code);
                var root = tree.GetRoot();
                return root.DescendantNodes()
                    .OfType<Microsoft.CodeAnalysis.CSharp.Syntax.FieldDeclarationSyntax>()
                    .Any(f =>
                        f.AttributeLists
                         .SelectMany(a => a.Attributes)
                         .Any(attr => attr.Name.ToString().Contains("SerializeField")));
            }
            catch (Exception ex)
            {
                Logger.Error($"Roslyn parse failed for {scriptPath}: {ex.Message}");
                return false;
            }
        }
    }
}
