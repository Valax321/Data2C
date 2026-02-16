using Radish.CodeGen;

namespace Radish.Gfx;

public class GfxCompiler(string inFile, string outSrc, string outHdr, string sym) 
    : Compiler(inFile, outSrc, outHdr, sym)
{
    public const string StageName = "gfx";
    
    public override async Task<int> Compile()
    {
        using var image = await GfxBinarizer.FromFile(InputFile, SymbolName);

        // Setup C files
        var hdrWriter = new CSourceWriter();
        hdrWriter.AppendStatement(new PragmaOnceStatement());
        
        var srcWriter = new CSourceWriter();
        srcWriter.AppendStatement(new IncludeStatement(OutputHeaderFile));
        
        // Output C sources
        image.WriteGfxHeaderInfo(hdrWriter);
        image.WriteGfxBinaryData(srcWriter);
        
        // Ensure output directory exists
        FileUtil.CreateDirectoryForFile(OutputHeaderFile);
        FileUtil.CreateDirectoryForFile(OutputSourceFile);

        await using (var src = File.OpenWrite(OutputSourceFile))
        {
            src.SetLength(0);
            await srcWriter.WriteTo(src);
        }

        await using (var hdr = File.OpenWrite(OutputHeaderFile))
        {
            hdr.SetLength(0);
            await hdrWriter.WriteTo(hdr);
        }
        
        return 0;
    }
}