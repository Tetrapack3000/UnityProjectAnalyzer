namespace UnityProjectAnalyzer.Models
{
    public class ScriptUsageInfo
    {
        public string ScriptName { get; set; } = string.Empty;
        public string Guid { get; set; } = string.Empty;
        public bool IsUsed { get; set; }
    }
}
