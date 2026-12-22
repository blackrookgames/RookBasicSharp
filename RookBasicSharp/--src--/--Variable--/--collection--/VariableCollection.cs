using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace RookBasicSharp;

/// <summary>Represents a collection of variables</summary>
public class VariableCollection : IVariableCollection
{
    #region nested

    /// <remarks>
    ///     Assume
    ///     <br/>- <paramref name="collection"/> is not null
    /// </remarks>
    private class ReadOnly(VariableCollection collection) : IROVariableCollection
    {
        private readonly VariableCollection f_Collection = collection;
        public Variable this[string? name] => 
            f_Collection[name];
        public bool Exists(string? name) => 
            f_Collection.Exists(name);
        public bool TryGet(string? name, [MaybeNullWhen(false)] out Variable variable) =>
            f_Collection.TryGet(name, out variable);
        public int Count => f_Collection.Count;
        public IEnumerator<Variable> GetEnumerator() => f_Collection.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => f_Collection.GetEnumerator();
    }

    #endregion

    #region fields

    private readonly Dictionary<string, Variable> f_Variables = [];

    #endregion

    #region methods

    /// <summary>Creates a read-only wrapper for the collection</summary>
    /// <returns>Created a read-only wrapper for the collection</returns>
    public IROVariableCollection AsReadOnly() => 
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
        { return f_Variables.EnsureCapacity(capacity); }
        catch when (capacity < 0)
        { throw new ArgumentOutOfRangeException(nameof(capacity), "Capacity cannot be negative."); }
    }

    /// <summary>
    ///     Shrinks the capacity of the underlying data structure to fit the number of commands
    /// </summary>
    public void TrimExcess()
    {
        f_Variables.TrimExcess();
    }

    #endregion

    #region IVariableCollection

    /// <inheritdoc/>
    public bool TryAdd(Variable variable)
    {
        return f_Variables.TryAdd(variable.Name, variable);
    }

    /// <inheritdoc/>
    public void Add(Variable variable)
    {
        if (TryAdd(variable)) return;
        throw new ArgumentException(
            $"A variable with the name {variable.Name} already exists.",
            nameof(variable));
    }

    /// <inheritdoc/>
    public bool Remove(string name)
    {
        return Remove(name, out _);
    }

    /// <inheritdoc/>
    public bool Remove(string name, [MaybeNullWhen(false)] out Variable variable)
    {
        return f_Variables.Remove(name, out variable);
    }

    /// <inheritdoc/>
    public void Clear()
    {
        f_Variables.Clear();
    }

    /// <inheritdoc/>
    public Variable this[string? name]
    {
        get
        {
            if (TryGet(name, out var variable))
                return variable;
            throw new BasicException($"{name} does not exist.");
        }
    }

    /// <inheritdoc/>
    public bool Exists(string? name)
    {
        if (name is not null)
            return f_Variables.ContainsKey(name);
        return false;
    }

    /// <inheritdoc/>
    public bool TryGet(string? name, [MaybeNullWhen(false)] out Variable variable)
    {
        if (name is not null)
            return f_Variables.TryGetValue(name, out variable);
        variable = default;
        return false;
    }

    /// <summary>Number of variables</summary>
    public int Count => f_Variables.Count;

    /// <summary>Gets an enumerator thru the variables</summary>
    /// <returns>Enumerator thru the variables</returns>
    public IEnumerator<Variable> GetEnumerator() => f_Variables.Values.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => f_Variables.Values.GetEnumerator();

    #endregion
}