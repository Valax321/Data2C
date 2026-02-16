namespace Radish.CodeGen;

public class PragmaWarningStatement(string warning) : IStatement
{
    public async Task WriteTo(TextWriter dest)
    {
        await dest.WriteLineAsync($"#pragma GCC diagnostic ignored \"{warning}\"");
    }
}