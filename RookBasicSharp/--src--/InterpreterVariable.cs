using System;
using System.Collections.Generic;

namespace RookBasicSharp;

/// <summary>Represents a variable for a BASIC interpreter</summary>
/// <param name="name">Variable name</param>
/// <param name="value">Variable value</param>
public readonly struct InterpreterVariable(string name, Value value)
{
    #region fields

    private readonly string? f_Name = name;

    private readonly Value f_Value = value;

    #endregion

    #region properties

    /// <summary>Variable name</summary>
    public string Name => f_Name ?? "";

    /// <summary>Variable value</summary>
    public Value Value => f_Value;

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