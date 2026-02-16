using Radish.CodeGen;

namespace Radish.Model;

public class MaterialData
{
    public required string TextureName;
    public MaterialFlags Flags = MaterialFlags.MDL_MATERIAL_FLAG_NONE;

    public StructBlock GetDefinition()
    {
        return new StructBlock
        {
            { "texture", new PointerToSymbol(TextureName) },
            { "flags", Flags }
        };
    }
}