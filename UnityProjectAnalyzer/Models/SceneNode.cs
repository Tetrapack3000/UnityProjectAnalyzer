namespace UnityProjectAnalyzer.Models
{
    public class SceneNode
    {
        public string Name { get; set; } = string.Empty;
        public List<SceneNode> Children { get; set; } = new();
    }
}
