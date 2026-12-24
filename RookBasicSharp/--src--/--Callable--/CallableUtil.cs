using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace RookBasicSharp;

/// <summary>Represents a context of callable commands/functions</summary>
public static class CallableUtil
{
    #region private methods

    /// <remarks>
    ///     Assume
    ///     <br/>- <paramref name="contains"/> is not null
    /// </remarks>
    private static bool MM_TryFind(Func<CallableHeader, bool> contains,
        CallableHeader header, out CallableHeader compatible)
    {
        if (contains(header))
        {
            compatible = header;
            return true;
        }
        if (!header.Special)
        {
            // Any input?
            compatible = CallableHeader.CreateRegular(header.Name, -1, header.OutputCount);
            if (contains(compatible)) return true;
            // Any output?
            compatible = CallableHeader.CreateRegular(header.Name, header.InputCount, -1);
            if (contains(compatible)) return true;
            // Any input or output?
            compatible = CallableHeader.CreateRegular(header.Name, -1, -1);
            if (contains(compatible)) return true;
            // Special?
            compatible = CallableHeader.CreateSpecial(header.Name);
            if (contains(compatible)) return true;
        }
        compatible = default;
        return false;
    }

    #endregion

    #region methods

    #region TryFind

    /// <summary>
    ///     Attempts to find a command/function header that's compatible with the given header
    /// </summary>
    /// <param name="collection">Collection</param>
    /// <param name="header">Header</param>
    /// <param name="compatible">Compatible header</param>
    /// <returns>Whether or not successful</returns>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="collection"/> is null
    /// </exception>
    public static bool TryFind(IReadOnlySet<CallableHeader> collection,
        CallableHeader header, out CallableHeader compatible)
    {
        ArgumentNullException.ThrowIfNull(collection);
        return MM_TryFind(collection.Contains, header, out compatible);
    }

    /// <summary>
    ///     Attempts to find a command/function header that's compatible with the given header
    /// </summary>
    /// <param name="dictionary">Dictionary</param>
    /// <param name="header">Header</param>
    /// <param name="compatible">Compatible header</param>
    /// <returns>Whether or not successful</returns>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="dictionary"/> is null
    /// </exception>
    public static bool TryFind<T>(IReadOnlyDictionary<CallableHeader, T> dictionary,
        CallableHeader header, out CallableHeader compatible)
    {
        ArgumentNullException.ThrowIfNull(dictionary);
        return MM_TryFind(dictionary.ContainsKey, header, out compatible);
    }

    /// <summary>
    ///     Attempts to find a command/function header that's compatible with the given header
    /// </summary>
    /// <param name="collection">Collection</param>
    /// <param name="header">Header</param>
    /// <param name="compatible">Compatible header</param>
    /// <returns>Whether or not successful</returns>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="collection"/> is null
    /// </exception>
    public static bool TryFind(IReadOnlyCollection<CallableHeader> collection,
        CallableHeader header, out CallableHeader compatible)
    {
        ArgumentNullException.ThrowIfNull(collection);
        return MM_TryFind(collection.Contains, header, out compatible);
    }

    /// <summary>
    ///     Attempts to find a command/function that's compatible with the given header
    /// </summary>
    /// <param name="context">Context</param>
    /// <param name="header">Header</param>
    /// <param name="callable">Found command/function</param>
    /// <returns>Whether or not successful</returns>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    public static bool TryFind(this CallableCollection context,
        CallableHeader header, [MaybeNullWhen(false)] out Callable callable)
    {
        if (MM_TryFind(context.Exists, header, out var compatible))
        {
            callable = context[compatible];
            return true;
        }
        else
        {
            callable = default;
            return false;
        }
    }

    #endregion

    #region TryFindFunc

    /// <summary>
    ///     Attempts to find a function header that's compatible with the given header
    /// </summary>
    /// <param name="collection">Collection</param>
    /// <param name="header">Header</param>
    /// <param name="compatible">Compatible header</param>
    /// <returns>Whether or not successful</returns>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="collection"/> is null
    /// </exception>
    public static bool TryFindFunc(IReadOnlySet<CallableHeader> collection,
        CallableHeader header, out CallableHeader compatible)
    {
        try
        {
            if (TryFind(collection, header, out compatible) && (!compatible.Special))
                return true;
            compatible = default;
            return false;
        }
        catch when (collection is null)
        { throw new ArgumentNullException(nameof(collection)); }
    }

    /// <summary>
    ///     Attempts to find a function header that's compatible with the given header
    /// </summary>
    /// <param name="dictionary">Dictionary</param>
    /// <param name="header">Header</param>
    /// <param name="compatible">Compatible header</param>
    /// <returns>Whether or not successful</returns>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="dictionary"/> is null
    /// </exception>
    public static bool TryFindFunc<T>(IReadOnlyDictionary<CallableHeader, T> dictionary,
        CallableHeader header, out CallableHeader compatible)
    {
        try
        {
            if (TryFind(dictionary, header, out compatible) && (!compatible.Special))
                return true;
            compatible = default;
            return false;
        }
        catch when (dictionary is null)
        { throw new ArgumentNullException(nameof(dictionary)); }
    }

    /// <summary>
    ///     Attempts to find a function header that's compatible with the given header
    /// </summary>
    /// <param name="collection">Collection</param>
    /// <param name="header">Header</param>
    /// <param name="compatible">Compatible header</param>
    /// <returns>Whether or not successful</returns>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="collection"/> is null
    /// </exception>
    public static bool TryFindFunc(IReadOnlyCollection<CallableHeader> collection,
        CallableHeader header, out CallableHeader compatible)
    {
        try
        {
            if (TryFind(collection, header, out compatible) && (!compatible.Special))
                return true;
            compatible = default;
            return false;
        }
        catch when (collection is null)
        { throw new ArgumentNullException(nameof(collection)); }
    }

    /// <summary>
    ///     Attempts to find a function that's compatible with the given header
    /// </summary>
    /// <param name="context">Context</param>
    /// <param name="header">Header</param>
    /// <param name="callable">Found function</param>
    /// <returns>Whether or not successful</returns>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    public static bool TryFindFunc(this CallableCollection context,
        CallableHeader header, [MaybeNullWhen(false)] out Callable callable)
    {
        try
        {
            if (TryFind(context, header, out callable) && (!callable.Header.Special))
                return true;
            callable = default;
            return false;
        }
        catch when (context is null)
        { throw new ArgumentNullException(nameof(context)); }
    }

    #endregion

    #region Find

    /// <summary>
    ///     Finds a command/function that's compatible with the given header
    /// </summary>
    /// <param name="context">Context</param>
    /// <param name="header">Header</param>
    /// <returns>Found command/function</returns>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     Command/function not found
    /// </exception>
    public static Callable Find(this CallableCollection context, CallableHeader header)
    {
        if (TryFind(context, header, out var callable)) return callable;
        throw new BasicException($"No valid overload for {callable}.");
    }

    #endregion

    #region FindFunc

    /// <summary>
    ///     Finds a function that's compatible with the given header
    /// </summary>
    /// <param name="context">Context</param>
    /// <param name="header">Header</param>
    /// <returns>Found function</returns>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     Function not found
    /// </exception>
    public static Callable FindFunc(this CallableCollection context, CallableHeader header)
    {
        if (TryFindFunc(context, header, out var callable)) return callable;
        throw new BasicException($"No valid function for {callable}.");
    }

    #endregion

    #endregion
}