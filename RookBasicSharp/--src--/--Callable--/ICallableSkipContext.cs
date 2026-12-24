using System;
using System.IO;

namespace RookBasicSharp;

/// <summary>Represents the context for skipping a special command</summary>
public interface ICallableSkipContext
{
    /// <summary>Lexical analyzer</summary>
    public Lexer Lexer { get; }

    /// <summary>
    ///     Skips an expression, 
    ///     advancing the lexical analyzer accordingly
    /// </summary>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    public void SkipExpression();

    /// <summary>
    ///     Skips a reference ("pointer") to a variable or array item, 
    ///     advancing the lexical analyzer accordingly
    /// </summary>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    public void SkipPointer();
}