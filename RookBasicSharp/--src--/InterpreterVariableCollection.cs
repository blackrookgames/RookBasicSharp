using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace RookBasicSharp;

public class InterpreterVariableCollection : IReadOnlyCollection<InterpreterVariable>
{
    #region init

    /// <remarks>
    ///     Assume
    ///     <br/>- <paramref name="interpreter"/> is not null
    ///     <br/><br/>
    ///     Also accessed by <see cref="RookBasicSharp.Interpreter"/>
    /// </remarks>
    internal InterpreterVariableCollection(Interpreter interpreter)
    {
        f_Interpreter = interpreter;
        f_Variables = [];
    }

    #endregion

    #region fields

    private readonly Interpreter f_Interpreter;
    private readonly Dictionary<string, ValueRef> f_Variables;

    #endregion

    #region properties

    /// <summary>Interpreter</summary>
    public Interpreter Interpreter => f_Interpreter;

    #endregion

    #region private methods

    private IEnumerator<InterpreterVariable> MM_GetEnumerator()
    {
        foreach ((var name, var valueRef) in f_Variables)
            yield return new(name, valueRef);
    }

    #endregion

    #region methods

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
    ///     Shrinks the capacity of the underlying data structure to fit the number of variables 
    ///     in the collection
    /// </summary>
    public void TrimExcess()
    {
        f_Variables.TrimExcess();
    }

    /// <summary>Checks whether or not the specified variable has been defined</summary>
    /// <param name="name">Variable name</param>
    /// <returns>Whether or not the specified variable has been defined</returns>
    public bool IsDefined(string? name)
    {
        if (name is null) return false;
        return f_Variables.ContainsKey(name);
    }

    /// <summary>Attempts to get a reference to the value of a variable</summary>
    /// <param name="name">Variable name</param>
    /// <param name="valueRef">Variable value reference</param>
    /// <returns>Whether or not successful</returns>
    public bool TryGet(string? name, [MaybeNullWhen(false)] out ValueRef valueRef)
    {
        if (name is not null)
            return f_Variables.TryGetValue(name, out valueRef);
        valueRef = default;
        return false;
    }

    /// <summary>
    ///     Gets a reference the value of the specified variable; 
    ///     if the variable does not exist, it is created
    /// </summary>
    /// <param name="name">Variable name</param>
    /// <returns>Variable value reference</returns>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="name"/> is null
    /// </exception>
    public ValueRef GetOrCreate(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        if (!f_Variables.TryGetValue(name, out var valueRef))
        {
            valueRef = new();
            f_Variables.Add(name, valueRef);
        }
        return valueRef;
    }

    /// <summary>Attempts to delete a variable</summary>
    /// <param name="name">Variable name</param>
    /// <returns>Whether or not successful</returns>
    public bool Delete(string? name)
    {
        return Delete(name, out _);
    }

    /// <summary>Attempts to delete a variable</summary>
    /// <param name="name">Variable name</param>
    /// <param name="value">Value of variable before it was deleted</param>
    /// <returns>Whether or not successful</returns>
    public bool Delete(string? name, out Value value)
    {
        if (name is not null)
        {
            if (f_Variables.Remove(name, out var valueRef))
            {
                value = valueRef.Value;
                return true;
            }
        }
        value = default;
        return false;
    }

    /// <summary>Deletes all variables in the collection</summary>
    public void Clear()
    {
        f_Variables.Clear();
    }

    #endregion

    #region operators

    /// <summary>Gets a reference to the value of a variable</summary>
    /// <param name="name">Variable name</param>
    /// <returns>Variable value reference</returns>
    /// <exception cref="BasicException">
    ///     <paramref name="name"/> does not refer to a defined variable
    /// </exception>
    public ValueRef this[string? name]
    {
        get
        {
            if (name is not null)
            {
                if (f_Variables.TryGetValue(name, out var valueRef))
                    return valueRef;
            }
            throw new BasicException($"No variable named \"{name}\" has been defined.");
        }
    }

    #endregion

    #region IReadOnlyCollection

    /// <summary>Number of variables in the collection</summary>
    public int Count => f_Variables.Count;

    /// <summary>Gets an enumerator thru the variables in the collection</summary>
    /// <returns>Enumerator thru the variables in the collection</returns>
    public IEnumerator<InterpreterVariable> GetEnumerator() => MM_GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => MM_GetEnumerator();

    #endregion
}