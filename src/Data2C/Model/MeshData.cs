using System.Drawing;
using System.Numerics;
using System.Runtime.InteropServices;
using Radish.CodeGen;

namespace Radish.Model;

public class MeshData(int vertexCount, int indexCount)
{
    public string SymbolName = string.Empty;
    public PrimitiveType Type = PrimitiveType.MDL_PRIMTYPE_TRIANGLES;
    public Vector4 Bounds;
    public int MaterialIndex;
    public readonly Vector3[] Positions = new Vector3[vertexCount];
    public readonly Vector3[] Normals = new Vector3[vertexCount];
    public readonly Vector2[] Texcoords = new Vector2[vertexCount];
    public readonly Vector4[] Colors = new Vector4[vertexCount];
    public readonly ushort[] Indices = new ushort[indexCount];

    public string IndexBufferName => $"{SymbolName}_indexBuffer";
    public string VertexBufferName => $"{SymbolName}_vertexBuffer";

    public StructBlock GetDefinition(string indexBuffer, string vertexBuffer)
    {
        return new StructBlock
        {
            { "indexBuffer", new Symbol(indexBuffer) },
            { "vertexBuffer", new Symbol(vertexBuffer) },
            { "bounds", ArrayBufferBlock.FromVector4(Bounds) },
            { "vertexCount", Positions.Length },
            { "indexCount", Indices.Length },
            { "materialIndex", MaterialIndex },
            { "primitiveType", Type }
        };
    }

    public ArrayBufferBlock GetBlockOfIndexData()
    {
        return ArrayBufferBlock.OfNumbers(false, Indices)
            .Mutate(x => x.MaxItemsPerLine = 3);
    }

    public ArrayBufferBlock GetBlockOfVertexData()
    {
        var vertexStructs = new List<StructBlock>();
        for (var i = 0; i < Positions.Length; ++i)
        {
            var n = Normals[i];
            var t = Texcoords[i];
            var c = Colors[i];
            
            var encTex = new ushort[2];
            encTex[0] = (ushort)(Math.Clamp(t.X, 0, 1) * ushort.MaxValue);
            encTex[1] = (ushort)(Math.Clamp(t.Y, 0, 1) * ushort.MaxValue);
            
            var encNormal = new short[3];
            encNormal[0] = (short)(Math.Clamp(n.X, -1, 1) * short.MaxValue);
            encNormal[1] = (short)(Math.Clamp(n.Y, -1, 1) * short.MaxValue);
            encNormal[2] = (short)(Math.Clamp(n.Z, -1, 1) * short.MaxValue);

            var cc = Color.FromArgb(
                (byte)(c.W * byte.MaxValue),
                (byte)(c.X * byte.MaxValue), 
                (byte)(c.Y * byte.MaxValue),
                (byte)(c.Z * byte.MaxValue));
            ushort colorCompressed = 0;
            colorCompressed |= (ushort)(cc.R >> 3);
            colorCompressed |= (ushort)((cc.G >> 2) << 5);
            colorCompressed |= (ushort)((cc.B >> 3) << 11);
            
            vertexStructs.Add(new StructBlock
            {
                { "pos", ArrayBufferBlock.FromVector3(Positions[i]) },
                { "normal", ArrayBufferBlock.OfNumbers(false, encNormal).Mutate(x => x.MaxItemsPerLine = -1) },
                { "texcoord", ArrayBufferBlock.OfNumbers(false, encTex).Mutate(x => x.MaxItemsPerLine = -1) },
                { "color", colorCompressed }
            }.Mutate(x => x.SingleLine = true));
        }

        return ArrayBufferBlock.OfBlocks(CollectionsMarshal.AsSpan(vertexStructs));
    }
}