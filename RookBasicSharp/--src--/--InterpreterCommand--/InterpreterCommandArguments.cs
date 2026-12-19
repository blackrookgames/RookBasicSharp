using System;
using System.Collections.Generic;

namespace RookBasicSharp;

/// <summary>Represents arguments for a BASIC command</summary>
/// <param name="input">Input arguments</param>
/// <param name="output">Output arguments; these are variable names</param>
public readonly struct InterpreterCommandArguments(
    IReadOnlyList<Value> input, IReadOnlyList<string> output)
{
    #region const

    private static readonly Value[] NoInput = [];
    private static readonly string[] NoOutput = [];

    #endregion

    #region fields

    private readonly IReadOnlyList<Value>? f_Input = input;
    private readonly IReadOnlyList<string>? f_Output = output;

    #endregion

    #region properties

    /// <summary>Input arguments</summary>
    public IReadOnlyList<Value> Input => f_Input ?? NoInput;

    /// <summary>Output arguments; these are variable names</summary>
    public IReadOnlyList<string> Output => f_Output ?? NoOutput;

    #endregion

    #region methods

    /// <summary>Deconstructor for <see cref="InterpreterCommandArguments"/></summary>
    /// <param name="input">Input arguments</param>
    /// <param name="output">Output arguments; these are variable names</param>
    public void Deconstruct(out IReadOnlyList<Value> input, out IReadOnlyList<string> output)
    {
        input = Input;
        output = Output;
    }

    #endregion
}