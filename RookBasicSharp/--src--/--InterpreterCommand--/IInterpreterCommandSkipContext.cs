using System;

namespace RookBasicSharp;

/// <summary>Represents a context for skipping over a BASIC command</summary>
public interface IInterpreterCommandSkipContext
{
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
    ///     Skips over an expression, 
    ///     advancing the lexical analyzer accordingly
    /// </summary>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    public void SkipExpression();

    /// <summary>
    ///     Skips over the arguments for a command, 
    ///     advancing the lexical analyzer accordingly
    /// </summary>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    public void SkipArguments();
}