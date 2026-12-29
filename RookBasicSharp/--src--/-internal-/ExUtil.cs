using System;
using System.Diagnostics.CodeAnalysis;

namespace RookBasicSharp;

internal static class ExUtil
{
    /// <summary>
    ///     Searches the exception and its inner exceptions for an exception of the target type.
    /// </summary>
    /// <typeparam name="TException">Target type</typeparam>
    /// <param name="exception">Exception to beginning searching thru</param>
    /// <param name="found">Found exception</param>
    /// <returns>Whether or not an exception of the target type was found</returns>
    public static bool TryFind<TException>(this Exception? exception, 
        [MaybeNullWhen(false)] out TException found)
    {
        while (exception is not null)
        {
            if (exception is TException _found)
            {
                found = _found;
                return true;
            }
            exception = exception.InnerException;
        }
        found = default;
        return false;
    }
}