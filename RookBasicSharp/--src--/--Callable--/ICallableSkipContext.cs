using System;
using System.IO;

namespace RookBasicSharp;

/// <summary>Represents the context for skipping a special command</summary>
public interface ICallableSkipContext
{
    /// <summary>Lexical analyzer</summary>
    public Lexer Lexer { get; }

    /// <summary>Asserts that the current token is of the specified type</summary>
    /// <param name="type">Target type</param>
    /// <exception cref="BasicException">
    ///     <see cref="Lexer"/>.Current.Type does not equal <paramref name="type"/>
    /// </exception>
    public void Match(TokenType type);

    /// <summary>
    ///     Skips an expression, 
    ///     advancing the lexical analyzer accordingly
    /// </summary>
    /// <returns>Expression return value</returns>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    public void SkipExpression();
}