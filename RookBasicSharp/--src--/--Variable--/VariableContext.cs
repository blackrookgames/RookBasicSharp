using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace RookBasicSharp;

/// <summary>Represents a context of variables</summary>
public class VariableContext : IReadOnlyVariableContext
{
    #region nested

    /// <remarks>
    ///     Assume
    ///     <br/>- <paramref name="context"/> is not null
    /// </remarks>
    private class ReadOnly(VariableContext context) : IReadOnlyVariableContext
    {
        private readonly VariableContext f_Context = context;
        public Variable this[string name] => 
            f_Context[name];
        public bool Exists(string name) => 
            f_Context.Exists(name);
        public bool TryGet(string name, [MaybeNullWhen(false)] out Variable variable) =>
            f_Context.TryGet(name, out variable);
        public int Count => f_Context.Count;
        public IEnumerator<Variable> GetEnumerator() => f_Context.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => f_Context.GetEnumerator();
    }

    #endregion

    #region fields

    private readonly Dictionary<string, Variable> f_Variables = [];

    #endregion

    #region methods

    /// <summary>Creates a read-only wrapper for the context</summary>
    /// <returns>Created a read-only wrapper for the context</returns>
    public IReadOnlyVariableContext AsReadOnly() => 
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

    /// <summary>Attempts to add a variable</summary>
    /// <param name="variable">Variable</param>
    /// <returns>Whether or not successful</returns>
    public bool TryAdd(Variable variable)
    {
        return f_Variables.TryAdd(variable.Name, variable);
    }

    /// <summary>Adds a variable</summary>
    /// <param name="variable">Variable to add</param>
    /// <exception cref="ArgumentException">
    ///     A variable with the same name already exists
    /// </exception>
    public void Add(Variable variable)
    {
        if (TryAdd(variable)) return;
        throw new ArgumentException(
            $"A variable with the name {variable.Name} already exists.",
            nameof(variable));
    }

    /// <summary>Attempts to remove a variable that matches the specified name</summary>
    /// <param name="name">Name</param>
    /// <returns>Whether or not successful</returns>
    public bool Remove(string name)
    {
        return Remove(name, out _);
    }

    /// <summary>Attempts to remove a variable that matches the specified name</summary>
    /// <param name="name">Name</param>
    /// <param name="variable">Removed variable</param>
    /// <returns>Whether or not successful</returns>
    public bool Remove(string name, [MaybeNullWhen(false)] out Variable variable)
    {
        return f_Variables.Remove(name, out variable);
    }

    /// <summary>Removes all variables</summary>
    public void Clear()
    {
        f_Variables.Clear();
    }

    #endregion

    #region IReadOnlyVariableContext

    /// <inheritdoc/>
    public Variable this[string name]
    {
        get
        {
            if (TryGet(name, out var variable))
                return variable;
            throw new BasicException($"{name} does not exist.");
        }
    }

    /// <inheritdoc/>
    public bool Exists(string name)
    {
        return f_Variables.ContainsKey(name);
    }

    /// <inheritdoc/>
    public bool TryGet(string name, [MaybeNullWhen(false)] out Variable variable)
    {
        return f_Variables.TryGetValue(name, out variable);
    }

    /// <summary>Number of variables</summary>
    public int Count => f_Variables.Count;

    /// <summary>Gets an enumerator thru the variables</summary>
    /// <returns>Enumerator thru the variables</returns>
    public IEnumerator<Variable> GetEnumerator() => f_Variables.Values.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => f_Variables.Values.GetEnumerator();

    #endregion
}