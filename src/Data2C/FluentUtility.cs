using System.Runtime.CompilerServices;

namespace Radish;

public static class FluentUtility
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T Mutate<T>(this T obj, Action<T> mutator) where T : class
    {
        mutator(obj);
        return obj;
    }
}