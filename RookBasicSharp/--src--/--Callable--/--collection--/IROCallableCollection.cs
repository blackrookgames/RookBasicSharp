using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace RookBasicSharp;

/// <summary>Represents a read-only collection of callable commands/functions</summary>
public interface IROCallableCollection : IReadOnlyCollection<Callable>
{
    /// <summary>
    ///     Checks whether or not a command/function with the specified header exists
    /// </summary>
    /// <param name="header">Header</param>
    /// <returns>Whether or not a command/function with the specified header exists</returns>
    public bool Exists(CallableHeader header);

    /// <summary>
    ///     Attempts to get the command/function that matches the specified header
    /// </summary>
    /// <param name="header">Header</param>
    /// <param name="callable">Retrieved command/function</param>
    /// <returns>Whether or not successful</returns>
    public bool TryGet(CallableHeader header, [MaybeNullWhen(false)] out Callable callable);

    /// <summary>Gets the command/function that matches the specified header</summary>
    /// <param name="header">Header</param>
    /// <returns>Retrieved command/function</returns>
    /// <exception cref="BasicException">
    ///     Command/function could not be found
    /// </exception>
    public Callable this[CallableHeader header] { get; }
}