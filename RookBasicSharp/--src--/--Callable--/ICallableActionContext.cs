using System;
using System.Collections.Generic;
using System.IO;

namespace RookBasicSharp;

/// <summary>Represents the context for a callable action</summary>
public interface ICallableActionContext
{
    /// <summary>Interpreter information</summary>
    public ICallableInterpreter Interpreter { get; }

    /// <summary>Scope information</summary>
    public ICallableScope Scope { get; }
    
    /// <summary>Input</summary>
    public IReadOnlyList<Value> Input { get; }
    
    /// <summary>Output</summary>
    public IReadOnlyList<ValueRef> Output { get; }

}