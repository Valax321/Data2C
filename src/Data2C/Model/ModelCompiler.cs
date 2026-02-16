using System.Numerics;
using Assimp;
using Assimp.Configs;
using Radish.CodeGen;

namespace Radish.Model;

public class ModelCompiler(string inFile, string outSrc, string outHdr, string symbol) 
    : Compiler(inFile, outSrc, outHdr, symbol)
{
    public const string StageName = "mdl";
    
    public override async Task<int> Compile()
    {
        using var context = new AssimpContext();
        context.SetConfig(new MeshVertexLimitConfig(ushort.MaxValue));
        
        var modelScene = context.ImportFile(InputFile,
            PostProcessPreset.ConvertToLeftHanded | PostProcessPreset.TargetRealTimeQuality
            | PostProcessSteps.OptimizeMeshes | PostProcessSteps.GenerateBoundingBoxes
        );

        var meshes = new List<MeshData>();
        var materials = new List<MaterialData>();

        // Populate the mesh data
        foreach (var mesh in modelScene.Meshes)
        {
            var indexBuffer = mesh.GetIndices().ToArray();
            var m = new MeshData(mesh.VertexCount, indexBuffer.Length)
            {
                MaterialIndex = mesh.MaterialIndex,
                Type = PrimitiveType.MDL_PRIMTYPE_TRIANGLES,
                Bounds = mesh.BoundingBox.ToSphereBounds()
            };
            
            meshes.Add(m);
            
            for (var i = 0; i < indexBuffer.Length; ++i)
                m.Indices[i] = (ushort)indexBuffer[i];

            for (var i = 0; i < mesh.VertexCount; ++i)
            {
                
                m.Positions[i] = mesh.Vertices[i];
                m.Normals[i] = mesh.Normals[i];
                if (mesh.HasTextureCoords(0))
                {
                    var t = mesh.TextureCoordinateChannels[0][i];
                    m.Texcoords[i] = new Vector2(t.X, t.Y);
                }
                if (mesh.HasVertexColors(0))
                {
                    m.Colors[i] = mesh.VertexColorChannels[0][i];
                }
                else
                {
                    m.Colors[i] = Vector4.One;
                }
            }
        }

        // Populate the material data
        foreach (var mat in modelScene.Materials)
        {
            if (mat.Name == "DefaultMaterial")
            {
                mat.Name = "textures/missing";
            }
            
            var m = new MaterialData
            {
                TextureName = FileUtil.SymbolizePath(mat.Name),
                Flags = MaterialFlags.MDL_MATERIAL_FLAG_NONE
            };
            
            materials.Add(m);
        }
        
        // Setup C files
        var hdrWriter = new CSourceWriter();
        hdrWriter.AppendStatement(new PragmaOnceStatement());
        hdrWriter.AppendStatement(new IncludeStatement("resources/mdl.h"));
        
        hdrWriter.AppendStatement(new GlobalDataDeclaration(SymbolName, "mdl_t")
        {
            IsExtern = true
        });
        
        var srcWriter = new CSourceWriter();
        srcWriter.AppendStatement(new IncludeStatement(OutputHeaderFile));

        var meshIndex = 0;
        foreach (var m in meshes)
        {
            m.SymbolName = $"meshData_{meshIndex++}";
            
            srcWriter.AppendStatement(new GlobalDataDeclaration(m.VertexBufferName, "mdl_vertex_t")
            {
                IsStatic = true,
                IsArray = true,
                Data = m.GetBlockOfVertexData()
            });
            
            srcWriter.AppendStatement(new GlobalDataDeclaration(m.IndexBufferName, "uint16_t")
            {
                IsStatic = true,
                IsArray = true,
                Data = m.GetBlockOfIndexData()
            });
        }

        foreach (var m in materials)
        {
            srcWriter.AppendStatement(new GlobalDataDeclaration(m.TextureName, "tex_t")
            {
                IsExtern = true
            });
        }
        
        srcWriter.AppendStatement(new GlobalDataDeclaration("meshList", "mdl_mesh_t")
        {
            IsArray = true,
            IsStatic = true,
            Data = ArrayBufferBlock.OfBlocks(
                meshes.Select(m => m.GetDefinition(m.IndexBufferName, m.VertexBufferName)).ToArray()
            )
        });

        srcWriter.AppendStatement(new GlobalDataDeclaration("materialList", "mdl_material_t")
        {
            IsStatic = true,
            IsArray = true,
            Data = ArrayBufferBlock.OfBlocks(
                materials.Select(m => m.GetDefinition()).ToArray()
            )
        });
        
        srcWriter.AppendStatement(new GlobalDataDeclaration(SymbolName, "mdl_t")
        {
            Data = new StructBlock
            {
                { "meshes", new Symbol("meshList") },
                { "materials", new Symbol("materialList") },
                { "bounds", ArrayBufferBlock.FromVector4(Vector4.Zero) }, // TODO: compute
                { "meshCount", meshes.Count },
                { "materialCount", materials.Count }
            }
        });
        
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