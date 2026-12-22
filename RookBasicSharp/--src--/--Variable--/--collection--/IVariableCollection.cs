using System;
using System.Diagnostics.CodeAnalysis;

namespace RookBasicSharp;

/// <summary>Represents a collection of variables</summary>
public interface IVariableCollection : IROVariableCollection
{
    #region methods

    /// <summary>Attempts to add a variable</summary>
    /// <param name="variable">Variable</param>
    /// <returns>Whether or not successful</returns>
    public bool TryAdd(Variable variable);

    /// <summary>Adds a variable</summary>
    /// <param name="variable">Variable to add</param>
    /// <exception cref="ArgumentException">
    ///     A variable with the same name already exists
    /// </exception>
    public void Add(Variable variable);

    /// <summary>Attempts to remove a variable that matches the specified name</summary>
    /// <param name="name">Name</param>
    /// <returns>Whether or not successful</returns>
    public bool Remove(string name);

    /// <summary>Attempts to remove a variable that matches the specified name</summary>
    /// <param name="name">Name</param>
    /// <param name="variable">Removed variable</param>
    /// <returns>Whether or not successful</returns>
    public bool Remove(string name, [MaybeNullWhen(false)] out Variable variable);

    /// <summary>Removes all variables</summary>
    public void Clear();

    #endregion
}