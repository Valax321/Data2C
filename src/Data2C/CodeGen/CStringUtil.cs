namespace Radish.CodeGen;

public static class CStringUtil
{
    public static string EscapeCString(this string? s)
    {
        if (s is null)
            return "NULL";
        
        return $"\"{s}\"";
    }
}