using System;
using System.Collections.Generic;
using System.IO;

namespace RookBasicSharp;

/// <summary>Represents the scope context</summary>
public interface ICallableScope
{
    /// <summary>Variables</summary>
    public IReadOnlyVariableContext Variables { get; }

    /// <summary>Commands/functions</summary>
    public IReadOnlyCallableContext Callables { get; }

    /// <summary>Scope input</summary>
    public IReadOnlyList<Value> Input { get; }

    /// <summary>Scope output</summary>
    public IReadOnlyList<ValueRef> Output { get; }
}