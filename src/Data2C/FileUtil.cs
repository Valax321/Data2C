using System.Text.RegularExpressions;

namespace Radish;

public static partial class FileUtil
{
    public static void CreateDirectoryForFile(string file)
    {
        var dir = Path.GetDirectoryName(file);
        if (dir != null)
            Directory.CreateDirectory(dir);
    }

    public static string SymbolizePath(string filePath)
    {
        return SymbolizeRegex().Replace(filePath, "__");
    }

    [GeneratedRegex(@"[\/\\]")]
    private static partial Regex SymbolizeRegex();
}