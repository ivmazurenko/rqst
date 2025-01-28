using System;

namespace Domain;

public static class ObjectExtensions
{
    public static T ThrowIfNull<T>(this T? @this) where T : class
    {
        if (@this is null) throw new InvalidOperationException("Value must not be null here.");

        return @this;
    }
}