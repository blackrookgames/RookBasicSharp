using System;
using System.IO;

namespace RookBasicSharp;

/// <summary>Represents a BASIC command context</summary>
public interface IInterpreterCommandContext
{
    /// <summary>Stream for user input</summary>
    public TextReader InStream { get; }

    /// <summary>Stream for text output</summary>
    public TextWriter OutStream { get; }

    /// <summary>Defined variables</summary>
    public InterpreterVariableCollection Variables { get; }

    /// <summary>Commands</summary>
    public InterpreterCommandCollection Commands { get; }
    
    /// <summary>Last seen token</summary>
    public OldToken LastToken { get; }

    /// <summary>Token before <see cref="LastToken"/></summary>
    public OldToken PrevToken { get; }

    /// <summary>Keyword token</summary>
    public OldToken Keyword { get; }

    /// <summary>Asserts that <see cref="LastToken"/> is of the specified type</summary>
    /// <param name="type">Target type</param>
    /// <exception cref="BasicException">
    ///     <see cref="LastToken"/>.Type does not equal <paramref name="type"/>
    /// </exception>
    public void Match(OldTokenType type);

    /// <summary>Advances the context to the next token</summary>
    /// <returns>Retrieved token</returns>
    /// <exception cref="BasicException">
    ///     Unexpected end of file
    /// </exception>
    public OldToken GetNextToken();

    /// <summary>Interprets an expression, advancing the context accordingly</summary>
    /// <returns>Expression return value</returns>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    public Value Expression();
}