using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace RookBasicSharp;

/// <summary>Represents a collection of callable commands/functions</summary>
public class CallableCollection : IROCallableCollection
{
    #region nested

    /// <remarks>
    ///     Assume
    ///     <br/>- <paramref name="collection"/> is not null
    /// </remarks>
    private class ReadOnly(CallableCollection collection) : IROCallableCollection
    {
        private readonly CallableCollection f_Collection = collection;
        public Callable this[CallableHeader header] => 
            f_Collection[header];
        public bool Exists(CallableHeader header) => 
            f_Collection.Exists(header);
        public bool TryGet(CallableHeader header, [MaybeNullWhen(false)] out Callable callable) =>
            f_Collection.TryGet(header, out callable);
        public int Count => f_Collection.Count;
        public IEnumerator<Callable> GetEnumerator() => f_Collection.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => f_Collection.GetEnumerator();
    }

    #endregion

    #region fields

    private readonly Dictionary<CallableHeader, Callable> f_Callables = [];

    #endregion

    #region methods

    /// <summary>Creates a read-only wrapper for the collection</summary>
    /// <returns>Created a read-only wrapper for the collection</returns>
    public IROCallableCollection AsReadOnly() => 
        new ReadOnly(this);

    /// <summary>
    ///     Ensures the capacity of the underlying data structure is at the specified minimum
    /// </summary>
    /// <param name="capacity">Minimum capacity</param>
    /// <returns>Current capacity</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    ///     <paramref name="capacity"/> is negative
    /// </exception>
    public int EnsureCapacity(int capacity)
    {
        try
        { return f_Callables.EnsureCapacity(capacity); }
        catch when (capacity < 0)
        { throw new ArgumentOutOfRangeException(nameof(capacity), "Capacity cannot be negative."); }
    }

    /// <summary>
    ///     Shrinks the capacity of the underlying data structure to fit the number of commands
    /// </summary>
    public void TrimExcess()
    {
        f_Callables.TrimExcess();
    }

    /// <summary>Attempts to add a command/function</summary>
    /// <param name="callable">Command/function</param>
    /// <returns>Whether or not successful</returns>
    public bool TryAdd(Callable callable)
    {
        return f_Callables.TryAdd(callable.Header, callable);
    }

    /// <summary>Adds a command/function</summary>
    /// <param name="callable">Command/function to add</param>
    /// <exception cref="ArgumentException">
    ///     A command/function with the same header already exists
    /// </exception>
    public void Add(Callable callable)
    {
        if (TryAdd(callable)) return;
        throw new ArgumentException(
            $"A command/function with the header {callable.Header} already exists.",
            nameof(callable));
    }

    /// <summary>Attempts to remove a command/function that matches the specified header</summary>
    /// <param name="header">Header</param>
    /// <returns>Whether or not successful</returns>
    public bool Remove(CallableHeader header)
    {
        return Remove(header, out _);
    }

    /// <summary>Attempts to remove a command/function that matches the specified header</summary>
    /// <param name="header">Header</param>
    /// <param name="callable">Removed command/function</param>
    /// <returns>Whether or not successful</returns>
    public bool Remove(CallableHeader header, [MaybeNullWhen(false)] out Callable callable)
    {
        return f_Callables.Remove(header, out callable);
    }

    /// <summary>Removes all commands/functions</summary>
    public void Clear()
    {
        f_Callables.Clear();
    }

    #endregion

    #region IReadOnlyCallableCollection

    /// <inheritdoc/>
    public Callable this[CallableHeader header]
    {
        get
        {
            if (TryGet(header, out var callable))
                return callable;
            throw new BasicException($"{header} does not exist.");
        }
    }

    /// <inheritdoc/>
    public bool Exists(CallableHeader header)
    {
        return f_Callables.ContainsKey(header);
    }

    /// <inheritdoc/>
    public bool TryGet(CallableHeader header, [MaybeNullWhen(false)] out Callable callable)
    {
        return f_Callables.TryGetValue(header, out callable);
    }

    /// <summary>Number of commands/functions</summary>
    public int Count => f_Callables.Count;

    /// <summary>Gets an enumerator thru the commands/functions</summary>
    /// <returns>Enumerator thru the commands/functions</returns>
    public IEnumerator<Callable> GetEnumerator() => f_Callables.Values.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => f_Callables.Values.GetEnumerator();

    #endregion
}