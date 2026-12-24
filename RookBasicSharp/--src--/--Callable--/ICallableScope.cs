using System;
using System.Collections.Generic;
using System.IO;

namespace RookBasicSharp;

/// <summary>Represents the scope context</summary>
public interface ICallableScope
{
    /// <summary>Variables</summary>
    public IROVariableCollection Variables { get; }

    /// <summary>Commands/functions</summary>
    public IROCallableCollection Callables { get; }

    /// <summary>Labels</summary>
    public IROLabelCollection Labels { get; }

    /// <summary>Data reader</summary>
    public DataReader DataReader { get; }

    /// <summary>Scope input</summary>
    public IReadOnlyList<Value> Input { get; }

    /// <summary>Scope output</summary>
    public IReadOnlyList<ValueRef> Output { get; }
}