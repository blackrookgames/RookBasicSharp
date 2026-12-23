using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace RookBasicSharp;

/// <summary>Represents a read-only collection of constants</summary>
public interface IROConstantCollection : IReadOnlyCollection<Constant>
{
    /// <summary>
    ///     Checks whether or not a constant with the specified name exists
    /// </summary>
    /// <param name="name">Name</param>
    /// <returns>Whether or not a constant with the specified name exists</returns>
    public bool Exists(CaselessString? name);

    /// <summary>
    ///     Attempts to get the constant that matches the specified name
    /// </summary>
    /// <param name="name">Name</param>
    /// <param name="constant">Retrieved constant</param>
    /// <returns>Whether or not successful</returns>
    public bool TryGet(CaselessString? name, [MaybeNullWhen(false)] out Constant constant);

    /// <summary>Gets the constant that matches the specified name</summary>
    /// <param name="name">Name</param>
    /// <returns>Retrieved constant</returns>
    /// <exception cref="BasicException">
    ///     Constant could not be found
    /// </exception>
    public Constant this[CaselessString? name] { get; }
}