using System;
using System.Collections.Generic;
using System.IO;

namespace RookBasicSharp;

/// <summary>Represents the context for a callable action</summary>
public interface ICallableActionContext
{
    /// <summary>Stream for user input</summary>
    public TextReader InStream { get; }

    /// <summary>Stream for text output</summary>
    public TextWriter OutStream { get; }

    /// <summary>Variables</summary>
    public IReadOnlyVariableContext Variables { get; }

    /// <summary>Commands/functions</summary>
    public IReadOnlyCallableContext Callables { get; }
    
    /// <summary>Input</summary>
    public IReadOnlyList<Value> Input { get; }
    
    /// <summary>Output</summary>
    public IReadOnlyList<ValueRef> Output { get; }

}