// ReSharper disable InconsistentNaming
namespace Radish.Model;

// These enums must mirror those in the resource file headers!
// The values and order doesn't matter, the codegen uses the actual enum names

public enum PrimitiveType
{
    MDL_PRIMTYPE_TRIANGLES,
    MDL_PRIMTYPE_POINTS,
    MDL_PRIMTYPE_LINES
}

[Flags]
public enum MaterialFlags
{
    MDL_MATERIAL_FLAG_NONE = 0
}
