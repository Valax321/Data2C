namespace Radish.CodeGen;

public class GlobalDataDeclaration(string name, string type) : IStatement
{
    public bool IsExtern { get; init; }
    public bool IsArray { get; init; }
    public bool IsStatic { get; init; }
    public IDataBlock? Data { get; init; }
    
    public async Task WriteTo(TextWriter dest)
    {
        if (IsExtern && IsStatic)
            throw new InvalidOperationException("Symbol cannot be both static and extern");

        if (IsExtern && Data != null)
            throw new InvalidOperationException("Extern symbol cannot have data");


        var modifiers = new List<string>();
        if (IsExtern)
            modifiers.Add("extern");
        if (IsStatic)
            modifiers.Add("static");
        modifiers.Add("const");
        
        var arrayStr = IsArray ? "[]" : string.Empty;

        await dest.WriteAsync($"{string.Join(' ', modifiers)} {type} {name}{arrayStr}");
        if (Data != null)
        {
            await dest.WriteAsync(" = ");
            await Data.WriteTo(dest);
        }
        
        await dest.WriteLineAsync(";");
    }
}