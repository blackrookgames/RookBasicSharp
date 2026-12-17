using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace RookBasicSharp;

/// <summary>Represents a collection of BASIC commands</summary>
/// <remarks>Command names are case-insensitive</remarks>
public class InterpreterCommandCollection : IReadOnlyCollection<InterpreterCommand>
{
    #region init

    /// <remarks>
    ///     Assume
    ///     <br/>- <paramref name="interpreter"/> is not null
    ///     <br/><br/>
    ///     Also accessed by <see cref="RookBasicSharp.Interpreter"/>
    /// </remarks>
    internal InterpreterCommandCollection(Interpreter interpreter)
    {
        f_Interpreter = interpreter;
        f_Commands = new(StringComparer.OrdinalIgnoreCase);
    }

    #endregion

    #region fields

    private readonly Interpreter f_Interpreter;
    private readonly Dictionary<string, InterpreterCommand> f_Commands;

    #endregion

    #region properties

    /// <summary>Interpreter</summary>
    public Interpreter Interpreter => f_Interpreter;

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
        { return f_Commands.EnsureCapacity(capacity); }
        catch when (capacity < 0)
        { throw new ArgumentOutOfRangeException(nameof(capacity), "Capacity cannot be negative."); }
    }

    /// <summary>
    ///     Shrinks the capacity of the underlying data structure to fit the number of commands
    /// </summary>
    public void TrimExcess()
    {
        f_Commands.TrimExcess();
    }

    /// <summary>Checks whether or not the specified command exists</summary>
    /// <param name="name">Command name</param>
    /// <returns>Whether or not the specified command exists</returns>
    /// <remarks>Command names are case-insensitive</remarks>
    public bool Exists(string? name)
    {
        if (name is null) return false;
        return f_Commands.ContainsKey(name);
    }

    /// <summary>Attempts to get the command with specified name</summary>
    /// <param name="name">Command name</param>
    /// <param name="command">Retrieved command</param>
    /// <returns>Whether or not successful</returns>
    /// <remarks>Command names are case-insensitive</remarks>
    public bool TryGet(string? name, [MaybeNullWhen(false)] out InterpreterCommand command)
    {
        if (name is not null)
            return f_Commands.TryGetValue(name, out command);
        command = default;
        return false;
    }

    /// <summary>Attempts to add a command</summary>
    /// <param name="name">Command name</param>
    /// <param name="action">Command action</param>
    /// <param name="skip">Command skip action</param>
    /// <returns>Whether or not successful</returns>
    /// <remarks>Command names are case-insensitive</remarks>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="name"/> is null
    ///     <br/>or<br/>
    ///     <paramref name="action"/> is null
    ///     <br/>or<br/>
    ///     <paramref name="skip"/> is null
    /// </exception>
    public bool TryAdd(string name, InterpreterCommandAction action, InterpreterCommandSkip skip)
    {
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(action);
        ArgumentNullException.ThrowIfNull(skip);
        return f_Commands.TryAdd(name, new(name, action, skip));
    }

    /// <summary>Adds a command</summary>
    /// <param name="name">Command name</param>
    /// <param name="action">Command action</param>
    /// <param name="skip">Command skip action</param>
    /// <remarks>Command names are case-insensitive</remarks>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="name"/> is null
    ///     <br/>or<br/>
    ///     <paramref name="action"/> is null
    ///     <br/>or<br/>
    ///     <paramref name="skip"/> is null
    /// </exception>
    /// <exception cref="ArgumentException">
    ///     A command with the same name already exists
    /// </exception>
    public void Add(string name, InterpreterCommandAction action, InterpreterCommandSkip skip)
    {
        try
        {
            if (TryAdd(name, action, skip))
                return;
            if (f_Commands.ContainsKey(name))
                throw new ArgumentException(
                    "A command with the specified name already exists.",
                    nameof(name));
        }
        catch when (name is null)
        { throw new ArgumentNullException(nameof(name)); }
        catch when (action is null)
        { throw new ArgumentNullException(nameof(action)); }
        catch when (skip is null)
        { throw new ArgumentNullException(nameof(skip)); }
    }

    /// <summary>Attempts to remove a command</summary>
    /// <param name="name">Command name</param>
    /// <returns>Whether or not successful</returns>
    /// <remarks>Command names are case-insensitive</remarks>
    public bool Remove(string? name)
    {
        return Remove(name, out _);
    }

    /// <summary>Attempts to remove a command</summary>
    /// <param name="name">Command name</param>
    /// <param name="command">Removed command</param>
    /// <returns>Whether or not successful</returns>
    /// <remarks>Command names are case-insensitive</remarks>
    public bool Remove(string? name, [MaybeNullWhen(false)] out InterpreterCommand command)
    {
        if (name is not null)
            return f_Commands.Remove(name, out command);
        command = default;
        return false;
    }

    /// <summary>Removes all commands</summary>
    public void Clear()
    {
        f_Commands.Clear();
    }

    #endregion

    #region operators

    /// <summary>Gets the command with the specified name</summary>
    /// <param name="name">Command name</param>
    /// <returns>Retrieved command</returns>
    /// <remarks>Command names are case-insensitive</remarks>
    /// <exception cref="BasicException">
    ///     <paramref name="name"/> does not refer to a command
    /// </exception>
    public InterpreterCommand this[string? name]
    {
        get
        {
            if (name is not null)
            {
                if (f_Commands.TryGetValue(name, out var action))
                    return action;
            }
            throw new BasicException($"{name} command does not exist.");
        }
    }

    #endregion

    #region IReadOnlyCollection

    /// <summary>Number of commands</summary>
    public int Count => f_Commands.Count;

    /// <summary>Gets an enumerator thru the commands</summary>
    /// <returns>Enumerator thru the commands</returns>
    public IEnumerator<InterpreterCommand> GetEnumerator() => f_Commands.Values.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => f_Commands.Values.GetEnumerator();

    #endregion
}