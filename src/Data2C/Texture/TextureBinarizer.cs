using System.Runtime.InteropServices;
using Radish.CodeGen;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;

namespace Radish.Texture;

public class TextureBinarizer(Image<Rgba32> sourceImage, string symbolName) : IDisposable
{
    public Image<Rgba32> SourceImage { get; } = sourceImage;

    public static async Task<TextureBinarizer> FromFile(string path, string sym)
    {
        var b = await Image.LoadAsync<Rgba32>(path);
        
        return new TextureBinarizer(b, sym);
    }

    public void WriteGfxHeaderInfo(CSourceWriter hdr)
    {
        hdr.AppendStatement(new IncludeStatement("resources/tex.h"));
        hdr.AppendStatement(new GlobalDataDeclaration(symbolName, "tex_t")
        {
            IsExtern = true
        });
    }

    public void WriteGfxBinaryData(CSourceWriter src)
    {
        var mips = new List<string>();
        
        for (var i = 0; i < 4; ++i)
        {
            var data = new List<uint>();

            var w = SourceImage.Width >> i;
            var h = SourceImage.Height >> i;

            if (w >> i <= 1 || h >> i <= 1)
                break;
            
            using var img = SourceImage.Clone(ctx 
                => ctx.Resize(w, h, KnownResamplers.NearestNeighbor));
            
            img.ProcessPixelRows(a =>
            {
                for (var j = 0; j < a.Height; ++j)
                {
                    var row = a.GetRowSpan(j);
                    foreach (ref var p in row)
                    {
                        data.Add(p.Rgba);
                    }
                }
            });
        
            // Write the image binary pixel data
            var gfxBlock = $"{symbolName}_mipData_{i}";
            src.AppendStatement(new GlobalDataDeclaration(gfxBlock, "uint32_t")
            {
                IsStatic = true,
                IsArray = true,
                Data = ArrayBufferBlock.OfNumbers(true, CollectionsMarshal.AsSpan(data))
                    .Mutate(x => x.MaxItemsPerLine = 8)
            });
            
            mips.Add(gfxBlock);
        }

        src.AppendStatement(new GlobalDataDeclaration($"{symbolName}_mips", "uint16_t* const")
        {
            IsArray = true,
            IsStatic = true,
            Data = ArrayBufferBlock.OfBlocks(
                mips.Select(x => new Symbol(x)).ToArray()
            )
        });
        
        // Write the gfx struct member fields
        src.AppendStatement(new GlobalDataDeclaration(symbolName, "tex_t")
        {
            Data = new StructBlock
            {
                { "width", SourceImage.Width },
                { "height", SourceImage.Height },
                { "mipData", new Symbol($"{symbolName}_mips") },
                { "mipCount", mips.Count }
            }
        });
    }

    public void Dispose()
    {
        GC.SuppressFinalize(this);
        SourceImage.Dispose();
    }
}