using System;
using System.IO;

namespace RookBasicSharp;

/// <summary>Represents the interpretation context</summary>
public interface ICallableInterpreter
{
    /// <summary>Stream for user input</summary>
    public TextReader InStream { get; }

    /// <summary>Stream for text output</summary>
    public TextWriter OutStream { get; }
}