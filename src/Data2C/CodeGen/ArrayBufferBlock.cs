using System.Globalization;
using System.Numerics;
using System.Runtime.InteropServices;

namespace Radish.CodeGen;

public class ArrayBufferBlock : IDataBlock
{
    public required IReadOnlyList<IDataBlock> Data { get; init; }
    public int MaxItemsPerLine { get; set; } = 1;
    
    public static ArrayBufferBlock OfNumbers<T>(bool hex, params ReadOnlySpan<T> data) 
        where T : INumber<T>
    {
        var strs = new StringBlock[data.Length];
        
        var b = new ArrayBufferBlock
        {
            Data = strs
        };

        for (var i = 0; i < data.Length; ++i)
        {
            strs[i] = new StringBlock(hex ? $"0x{data[i].ToString($"x{Marshal.SizeOf<T>() * 2}", null)}" : data[i].ToString());
        }

        return b;
    }

    public static ArrayBufferBlock OfStrings(params ReadOnlySpan<string?> data)
    {
        var strs = new StringBlock[data.Length];
        
        var b = new ArrayBufferBlock
        {
            Data = strs
        };

        for (var i = 0; i < data.Length; ++i)
        {
            strs[i] = new StringBlock(data[i] ?? null, true);
        }

        return b;
    }

    public static ArrayBufferBlock OfBlocks(params ReadOnlySpan<IDataBlock> blocks)
    {
        var bb = new IDataBlock[blocks.Length];
        blocks.CopyTo(bb);

        var arb = new ArrayBufferBlock
        {
            Data = bb
        };

        return arb;
    }

    public static ArrayBufferBlock FromVector2(Vector2 vec)
    {
        var strs = new StringBlock[2];
        strs[0] = new StringBlock(vec.X.ToString(CultureInfo.InvariantCulture));
        strs[1] = new StringBlock(vec.Y.ToString(CultureInfo.InvariantCulture));

        return new ArrayBufferBlock
        {
            Data = strs,
            MaxItemsPerLine = -1
        };
    }
    
    public static ArrayBufferBlock FromVector3(Vector3 vec)
    {
        var strs = new StringBlock[3];
        strs[0] = new StringBlock(vec.X.ToString(CultureInfo.InvariantCulture));
        strs[1] = new StringBlock(vec.Y.ToString(CultureInfo.InvariantCulture));
        strs[2] = new StringBlock(vec.Z.ToString(CultureInfo.InvariantCulture));

        return new ArrayBufferBlock
        {
            Data = strs,
            MaxItemsPerLine = -1
        };
    }
    
    public static ArrayBufferBlock FromVector4(Vector4 vec)
    {
        var strs = new StringBlock[4];
        strs[0] = new StringBlock(vec.X.ToString(CultureInfo.InvariantCulture));
        strs[1] = new StringBlock(vec.Y.ToString(CultureInfo.InvariantCulture));
        strs[2] = new StringBlock(vec.Z.ToString(CultureInfo.InvariantCulture));
        strs[3] = new StringBlock(vec.W.ToString(CultureInfo.InvariantCulture));

        return new ArrayBufferBlock
        {
            Data = strs,
            MaxItemsPerLine = -1
        };
    }
    
    public async Task WriteTo(TextWriter dest)
    {
        await dest.WriteAsync("{");
        var c = 0;
        for (var i = 0; i < Data.Count; ++i)
        {
            if (c % MaxItemsPerLine == 0 && MaxItemsPerLine >= 0)
            {
                await dest.WriteLineAsync();
                await dest.WriteAsync("    ");
            }
            await Data[i].WriteTo(dest);
            await dest.WriteAsync(", ");
            c++;
        }

        if (MaxItemsPerLine >= 0)
            await dest.WriteLineAsync();
        await dest.WriteAsync("}");
    }
}