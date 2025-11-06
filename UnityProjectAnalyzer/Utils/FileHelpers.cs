namespace UnityProjectAnalyzer.Utils
{
    public static class FileHelpers
    {
        public static IEnumerable<string> EnumerateFilesSafe(string root, string pattern)
        {
            try
            {
                return Directory.EnumerateFiles(root, pattern, SearchOption.AllDirectories);
            }
            catch
            {
                return Enumerable.Empty<string>();
            }
        }
    }
}
