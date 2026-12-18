using System;

namespace RookBasicSharp;

/// <summary>Represents a variable for a BASIC interpreter</summary>
/// <param name="name">Variable name</param>
/// <param name="valueRef">Variable value reference</param>
public readonly struct InterpreterVariable(string name, ValueRef valueRef)
{
    #region const

    private static readonly ValueRef FallbackRef = new();

    #endregion

    #region fields

    private readonly string? f_Name = name;

    private readonly ValueRef? f_ValueRef = valueRef;

    #endregion

    #region properties

    /// <summary>Variable name</summary>
    public string Name => f_Name ?? "";

    /// <summary>Variable value reference</summary>
    public ValueRef ValueRef => f_ValueRef ?? FallbackRef;

    #endregion

    #region methods

    /// <summary>Deconstructor for <see cref="InterpreterVariable"/></summary>
    /// <param name="name">Variable name</param>
    /// <param name="valueRef">Variable value reference</param>
    public void Deconstruct(out string name, out ValueRef valueRef)
    {
        name = Name;
        valueRef = ValueRef;
    }

    #endregion
}