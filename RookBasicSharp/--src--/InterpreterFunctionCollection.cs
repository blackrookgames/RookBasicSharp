using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace RookBasicSharp;

/// <summary>Represents a collection of BASIC functions</summary>
/// <remarks>Function names are case-insensitive</remarks>
public class InterpreterFunctionCollection : IReadOnlyCollection<InterpreterFunction>
{
    #region init

    /// <remarks>
    ///     Assume
    ///     <br/>- <paramref name="interpreter"/> is not null
    ///     <br/><br/>
    ///     Also accessed by <see cref="RookBasicSharp.Interpreter"/>
    /// </remarks>
    internal InterpreterFunctionCollection(Interpreter interpreter)
    {
        f_Interpreter = interpreter;
        f_Functions = new(StringComparer.OrdinalIgnoreCase);
    }

    #endregion

    #region fields

    private readonly Interpreter f_Interpreter;
    private readonly Dictionary<string, InterpreterFunctionAction> f_Functions;

    #endregion

    #region properties

    /// <summary>Interpreter</summary>
    public Interpreter Interpreter => f_Interpreter;

    #endregion

    #region private methods

    private IEnumerator<InterpreterFunction> MM_GetEnumerator()
    {
        foreach ((var name, var value) in f_Functions)
            yield return new(name, value);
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
        { return f_Functions.EnsureCapacity(capacity); }
        catch when (capacity < 0)
        { throw new ArgumentOutOfRangeException(nameof(capacity), "Capacity cannot be negative."); }
    }

    /// <summary>
    ///     Shrinks the capacity of the underlying data structure to fit the number of functions
    /// </summary>
    public void TrimExcess()
    {
        f_Functions.TrimExcess();
    }

    /// <summary>Checks whether or not the specified function exists</summary>
    /// <param name="name">Function name</param>
    /// <returns>Whether or not the specified function exists</returns>
    /// <remarks>Function names are case-insensitive</remarks>
    public bool Exists(string? name)
    {
        if (name is null) return false;
        return f_Functions.ContainsKey(name);
    }

    /// <summary>Attempts to get a function action</summary>
    /// <param name="name">Function name</param>
    /// <param name="action">Function action</param>
    /// <returns>Whether or not successful</returns>
    /// <remarks>Function names are case-insensitive</remarks>
    public bool TryGet(string? name, [MaybeNullWhen(false)] out InterpreterFunctionAction action)
    {
        if (name is not null)
            return f_Functions.TryGetValue(name, out action);
        action = default;
        return false;
    }

    /// <summary>Attempts to add a function</summary>
    /// <param name="name">Function name</param>
    /// <param name="action">Function action</param>
    /// <returns>Whether or not successful</returns>
    /// <remarks>Function names are case-insensitive</remarks>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="name"/> is null
    ///     <br/>or<br/>
    ///     <paramref name="action"/> is null
    /// </exception>
    public bool TryAdd(string name, InterpreterFunctionAction action)
    {
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(action);
        return f_Functions.TryAdd(name, action);
    }

    /// <summary>Adds a function</summary>
    /// <param name="name">Function name</param>
    /// <param name="action">Function action</param>
    /// <remarks>Function names are case-insensitive</remarks>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="name"/> is null
    ///     <br/>or<br/>
    ///     <paramref name="action"/> is null
    /// </exception>
    /// <exception cref="ArgumentException">
    ///     A function with the same name already exists
    /// </exception>
    public void Add(string name, InterpreterFunctionAction action)
    {
        try
        {
            if (TryAdd(name, action))
                return;
            if (f_Functions.ContainsKey(name))
                throw new ArgumentException(
                    "A function with the specified name already exists.",
                    nameof(name));
        }
        catch when (name is null)
        { throw new ArgumentNullException(nameof(name)); }
        catch when (action is null)
        { throw new ArgumentNullException(nameof(action)); }
    }

    /// <summary>Attempts to remove a function</summary>
    /// <param name="name">Function name</param>
    /// <returns>Whether or not successful</returns>
    /// <remarks>Function names are case-insensitive</remarks>
    public bool Remove(string? name)
    {
        return Remove(name, out _);
    }

    /// <summary>Attempts to remove a function</summary>
    /// <param name="name">Function name</param>
    /// <param name="action">Function action</param>
    /// <returns>Whether or not successful</returns>
    /// <remarks>Function names are case-insensitive</remarks>
    public bool Remove(string? name, [MaybeNullWhen(false)] out InterpreterFunctionAction action)
    {
        if (name is not null)
            return f_Functions.Remove(name, out action);
        action = default;
        return false;
    }

    /// <summary>Removes all functions</summary>
    public void Clear()
    {
        f_Functions.Clear();
    }

    #endregion

    #region operators

    /// <summary>Gets a function action</summary>
    /// <param name="name">Function name</param>
    /// <returns>Function action</returns>
    /// <remarks>Function names are case-insensitive</remarks>
    /// <exception cref="BasicException">
    ///     <paramref name="name"/> does not refer to a function
    /// </exception>
    public InterpreterFunctionAction this[string? name]
    {
        get
        {
            if (name is not null)
            {
                if (f_Functions.TryGetValue(name, out var action))
                    return action;
            }
            throw new BasicException($"{name} function does not exist.");
        }
    }

    #endregion

    #region IReadOnlyCollection

    /// <summary>Number of functions</summary>
    public int Count => f_Functions.Count;

    /// <summary>Gets an enumerator thru the functions</summary>
    /// <returns>Enumerator thru the functions</returns>
    public IEnumerator<InterpreterFunction> GetEnumerator() => MM_GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => MM_GetEnumerator();

    #endregion
}