namespace Radish.CodeGen;

public sealed class IncludeStatement(string path, bool isSystemPath = false) : IStatement
{
    public async Task WriteTo(TextWriter dest)
    {
        await dest.WriteLineAsync(isSystemPath ? $"#include <{path}>" : $"#include \"{path}\"");
    }
}