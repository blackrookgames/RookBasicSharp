using System;
using System.Collections.Generic;

namespace RookBasicSharp;

/// <summary>Represents a variable for a BASIC interpreter</summary>
/// <param name="name">Variable name</param>
/// <param name="value">Variable value</param>
public readonly struct InterpreterVariable(string name, Value value)
{
    #region properties

    /// <summary>Variable name</summary>
    public string Name { get; } = name;

    /// <summary>Variable value</summary>
    public Value Value { get; } = value;

    #endregion

    #region methods

    /// <summary>Deconstructor for <see cref="InterpreterVariable"/></summary>
    /// <param name="name">Variable name</param>
    /// <param name="value">Variable value</param>
    public void Deconstruct(out string name, out Value value)
    {
        name = Name;
        value = Value;
    }

    #endregion
}