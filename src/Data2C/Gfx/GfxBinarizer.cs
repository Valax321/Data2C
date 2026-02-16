using System.Runtime.InteropServices;
using Radish.CodeGen;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace Radish.Gfx;

public class GfxBinarizer(Image<Rgba32> image, string symbolName) : IDisposable
{
    public Image<Rgba32> ImageData { get; } = image;

    public static async Task<GfxBinarizer> FromFile(string path, string sym)
    {
        var b = await Image.LoadAsync<Rgba32>(path);
        return new GfxBinarizer(b, sym);
    }

    public void WriteGfxHeaderInfo(CSourceWriter hdr)
    {
        hdr.AppendStatement(new IncludeStatement("resources/gfx.h"));
        hdr.AppendStatement(new GlobalDataDeclaration(symbolName, "gfx_t")
        {
            IsExtern = true
        });
    }

    public void WriteGfxBinaryData(CSourceWriter src)
    {
        var data = new List<uint>();
        ImageData.ProcessPixelRows(a =>
        {
            for (var i = 0; i < a.Height; ++i)
            {
                var row = a.GetRowSpan(i);
                foreach (ref var p in row)
                {
                    data.Add(p.Rgba);
                }
            }
        });
        
        // Write the image binary pixel data
        var gfxBlock = $"{symbolName}_pixelData";
        src.AppendStatement(new GlobalDataDeclaration(gfxBlock, "uint32_t")
        {
            IsStatic = true,
            IsArray = true,
            Data = ArrayBufferBlock.OfNumbers(true, CollectionsMarshal.AsSpan(data))
                .Mutate(x => x.MaxItemsPerLine = 8)
        });

        // Write the gfx struct member fields
        src.AppendStatement(new GlobalDataDeclaration(symbolName, "gfx_t")
        {
            Data = new StructBlock
            {
                { "width", ImageData.Width },
                { "height", ImageData.Height },
                { "pixelData", new Symbol(gfxBlock) }
            }
        });
    }

    public void Dispose()
    {
        GC.SuppressFinalize(this);
        ImageData.Dispose();
    }
}