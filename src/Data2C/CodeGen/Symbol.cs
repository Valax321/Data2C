namespace Radish.CodeGen;

public class Symbol(string name) : IDataBlock
{
    public async Task WriteTo(TextWriter dest)
    {
        await dest.WriteAsync(name);
    }
}