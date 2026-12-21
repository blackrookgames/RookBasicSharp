using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace RookBasicSharp;

/// <summary>Represents a read-only context of variables</summary>
public interface IReadOnlyVariableContext : IReadOnlyCollection<Variable>
{
    /// <summary>
    ///     Checks whether or not a variable with the specified name exists
    /// </summary>
    /// <param name="name">Name</param>
    /// <returns>Whether or not a variable with the specified name exists</returns>
    public bool Exists(string name);

    /// <summary>
    ///     Attempts to get the variable that matches the specified name
    /// </summary>
    /// <param name="name">Name</param>
    /// <param name="variable">Retrieved variable</param>
    /// <returns>Whether or not successful</returns>
    public bool TryGet(string name, [MaybeNullWhen(false)] out Variable variable);

    /// <summary>Gets the variable that matches the specified name</summary>
    /// <param name="name">Name</param>
    /// <returns>Retrieved variable</returns>
    /// <exception cref="BasicException">
    ///     Variable could not be found
    /// </exception>
    public Variable this[string name] { get; }
}