using System;
using System.Collections.Generic;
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

    /// <summary>Lexical analyzer</summary>
    public Lexer Lexer { get; }

    /// <summary>Keyword token</summary>
    public Token Keyword { get; }

    /// <summary>Asserts that the current token is of the specified type</summary>
    /// <param name="type">Target type</param>
    /// <exception cref="BasicException">
    ///     <see cref="Lexer"/>.Current.Type does not equal <paramref name="type"/>
    /// </exception>
    public void Match(TokenType type);

    /// <summary>
    ///     Interprets an expression, 
    ///     advancing the lexical analyzer accordingly
    /// </summary>
    /// <returns>Expression return value</returns>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    public Value Expression();

    /// <summary>
    ///     Gets the arguments for a command, 
    ///     advancing the lexical analyzer accordingly
    /// </summary>
    /// <returns>Command arguments</returns>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    public InterpreterCommandArguments GetArguments();
}