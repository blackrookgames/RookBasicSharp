using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace RookBasicSharp;

/// <summary>Represents a collection of constants</summary>
public class ConstantCollection : IROConstantCollection
{
    #region nested

    /// <remarks>
    ///     Assume
    ///     <br/>- <paramref name="collection"/> is not null
    /// </remarks>
    private class ReadOnly(ConstantCollection collection) : IROConstantCollection
    {
        private readonly ConstantCollection f_Collection = collection;
        public Constant this[CaselessString? name] => 
            f_Collection[name];
        public bool Exists(CaselessString? name) => 
            f_Collection.Exists(name);
        public bool TryGet(CaselessString? name, [MaybeNullWhen(false)] out Constant constant) =>
            f_Collection.TryGet(name, out constant);
        public int Count => f_Collection.Count;
        public IEnumerator<Constant> GetEnumerator() => f_Collection.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => f_Collection.GetEnumerator();
    }

    #endregion

    #region fields

    private readonly Dictionary<CaselessString, Constant> f_Constants = [];

    #endregion

    #region methods

    /// <summary>Creates a read-only wrapper for the collection</summary>
    /// <returns>Created a read-only wrapper for the collection</returns>
    public IROConstantCollection AsReadOnly() => 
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
        { return f_Constants.EnsureCapacity(capacity); }
        catch when (capacity < 0)
        { throw new ArgumentOutOfRangeException(nameof(capacity), "Capacity cannot be negative."); }
    }

    /// <summary>
    ///     Shrinks the capacity of the underlying data structure to fit the number of commands
    /// </summary>
    public void TrimExcess()
    {
        f_Constants.TrimExcess();
    }

    /// <summary>Attempts to add a constant</summary>
    /// <param name="constant">Constant</param>
    /// <returns>Whether or not successful</returns>
    public bool TryAdd(Constant constant)
    {
        return f_Constants.TryAdd(constant.Name, constant);
    }

    /// <summary>Adds a constant</summary>
    /// <param name="constant">Constant to add</param>
    /// <exception cref="ArgumentException">
    ///     A constant with the same name already exists
    /// </exception>
    public void Add(Constant constant)
    {
        if (TryAdd(constant)) return;
        throw new ArgumentException(
            $"A constant with the name {constant.Name} already exists.",
            nameof(constant));
    }

    /// <summary>Attempts to remove a constant that matches the specified name</summary>
    /// <param name="name">Name</param>
    /// <returns>Whether or not successful</returns>
    public bool Remove(CaselessString name)
    {
        return Remove(name, out _);
    }

    /// <summary>Attempts to remove a constant that matches the specified name</summary>
    /// <param name="name">Name</param>
    /// <param name="constant">Removed constant</param>
    /// <returns>Whether or not successful</returns>
    public bool Remove(CaselessString name, [MaybeNullWhen(false)] out Constant constant)
    {
        return f_Constants.Remove(name, out constant);
    }

    /// <summary>Removes all constants</summary>
    public void Clear()
    {
        f_Constants.Clear();
    }

    #endregion

    #region IROConstantCollection

    /// <inheritdoc/>
    public Constant this[CaselessString? name]
    {
        get
        {
            if (TryGet(name, out var constant))
                return constant;
            throw new BasicException($"{name} does not exist.");
        }
    }

    /// <inheritdoc/>
    public bool Exists(CaselessString? name)
    {
        if (name is not null)
            return f_Constants.ContainsKey(name);
        return false;
    }

    /// <inheritdoc/>
    public bool TryGet(CaselessString? name, [MaybeNullWhen(false)] out Constant constant)
    {
        if (name is not null)
            return f_Constants.TryGetValue(name, out constant);
        constant = default;
        return false;
    }

    /// <summary>Number of constants</summary>
    public int Count => f_Constants.Count;

    /// <summary>Gets an enumerator thru the constants</summary>
    /// <returns>Enumerator thru the constants</returns>
    public IEnumerator<Constant> GetEnumerator() => f_Constants.Values.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => f_Constants.Values.GetEnumerator();

    #endregion
}