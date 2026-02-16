using System.Numerics;
using Assimp;

namespace Radish.Model;

public static class BoundingBoxExtensions
{
    public static Vector4 ToSphereBounds(this BoundingBox bbox)
    {
        var center = (bbox.Min + bbox.Max) * 0.5f;
        var radius = MathF.Max(Vector3.Distance(center, bbox.Max), Vector3.Distance(center, bbox.Max));

        return new Vector4(center, radius);
    }
}