namespace Radish.CodeGen;

public class PointerToSymbol(string? symName) : IDataBlock
{
    public async Task WriteTo(TextWriter dest)
    {
        await dest.WriteAsync(symName != null ? $"&{symName}" : "NULL");
    }
}