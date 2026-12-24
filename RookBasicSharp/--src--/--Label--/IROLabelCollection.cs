using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace RookBasicSharp;

/// <summary>Represents a read-only collection of labels</summary>
public interface IROLabelCollection : IReadOnlyCollection<Label>
{
    /// <summary>
    ///     Checks whether or not a label with the specified name exists
    /// </summary>
    /// <param name="name">Name</param>
    /// <returns>Whether or not a label with the specified name exists</returns>
    public bool Exists(string? name);

    /// <summary>
    ///     Attempts to get the label that matches the specified name
    /// </summary>
    /// <param name="name">Name</param>
    /// <param name="label">Retrieved label</param>
    /// <returns>Whether or not successful</returns>
    public bool TryGet(string? name, [MaybeNullWhen(false)] out Label label);

    /// <summary>Gets the label that matches the specified name</summary>
    /// <param name="name">Name</param>
    /// <returns>Retrieved label</returns>
    /// <exception cref="BasicException">
    ///     Label could not be found
    /// </exception>
    public Label this[string? name] { get; }
}