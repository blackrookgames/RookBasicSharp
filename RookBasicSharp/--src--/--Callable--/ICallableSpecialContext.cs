using System;
using System.IO;

namespace RookBasicSharp;

/// <summary>Represents the context for a special command</summary>
public interface ICallableSpecialContext
{
    /// <summary>Stream for user input</summary>
    public TextReader InStream { get; }

    /// <summary>Stream for text output</summary>
    public TextWriter OutStream { get; }

    /// <summary>Lexical analyzer</summary>
    public Lexer Lexer { get; }

    /// <summary>Variables</summary>
    public IReadOnlyVariableContext Variables { get; }

    /// <summary>Commands/functions</summary>
    public IReadOnlyCallableContext Callables { get; }
    
    /// <summary>
    ///     Gets the variable with the specified name, 
    ///     creating it if it doesn't exist
    /// </summary>
    /// <param name="name">Variable name</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="name"/> is null
    /// </exception>
    public Variable GetOrCreateVariable(string name);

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
}