namespace Radish;

public abstract class Compiler(string inFile, string outSrc, string outHdr, string symbol)
{
    protected string InputFile => inFile;
    protected string OutputSourceFile => outSrc;
    protected string OutputHeaderFile => outHdr;
    protected string SymbolName => symbol;
    
    public abstract Task<int> Compile();
}