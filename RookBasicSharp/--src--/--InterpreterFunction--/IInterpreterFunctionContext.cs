using System;
using System.Collections.Generic;
using System.IO;

namespace RookBasicSharp;

/// <summary>Represents a BASIC function context</summary>
public interface IInterpreterFunctionContext
{
    /// <summary>Stream for user input</summary>
    public TextReader InStream { get; }

    /// <summary>Stream for text output</summary>
    public TextWriter OutStream { get; }

    /// <summary>Defined variables</summary>
    public InterpreterVariableCollection Variables { get; }

    /// <summary>Commands</summary>
    public InterpreterCommandCollection Commands { get; }

    /// <summary>Arguments</summary>
    public IReadOnlyList<Value> Arguments { get; }
}