namespace Radish.CodeGen;

public class StringBlock(string? str, bool escape = false) : IDataBlock
{
    public async Task WriteTo(TextWriter dest)
    {
        await dest.WriteAsync(escape ? str.EscapeCString() : str);
    }
}