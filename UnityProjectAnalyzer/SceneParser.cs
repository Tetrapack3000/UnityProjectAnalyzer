using System.Text;
using YamlDotNet.RepresentationModel;
using UnityProjectAnalyzer.Models;

namespace UnityProjectAnalyzer
{
    public static class SceneParser
    {
        public static string ParseScene(string scenePath)
        {
            using var reader = new StreamReader(scenePath);
            var yaml = new YamlStream();
            yaml.Load(reader);

            // Build scene node hierarchy from YAML.
            var sb = new StringBuilder();
            sb.AppendLine($"Scene: {Path.GetFileNameWithoutExtension(scenePath)}");

            foreach (var document in yaml.Documents)
            {
                if (document.RootNode is YamlMappingNode root)
                {
                    foreach (var entry in root.Children)
                    {
                        if (entry.Key is YamlScalarNode key)
                        {
                            sb.AppendLine($"  - {key.Value}");
                        }
                    }
                }
            }

            return sb.ToString();
        }
    }
}
