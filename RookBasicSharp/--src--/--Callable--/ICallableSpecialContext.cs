using System;
using System.IO;

namespace RookBasicSharp;

/// <summary>Represents the context for a special command</summary>
public interface ICallableSpecialContext
{
    /// <summary>Interpreter information</summary>
    public ICallableInterpreter Interpreter { get; }

    /// <summary>Scope information</summary>
    public ICallableScope Scope { get; }
    
    /// <summary>Lexical analyzer</summary>
    public Lexer Lexer { get; }

    /// <summary>
    ///     Gets the variable with the specified name, 
    ///     creating it if it doesn't exist
    /// </summary>
    /// <param name="name">Variable name</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="name"/> is null
    /// </exception>
    public Variable GetOrCreateVariable(string name);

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
    ///     Interprets a reference ("pointer") to a variable or array item, 
    ///     advancing the lexical analyzer accordingly
    /// </summary>
    /// <returns>Value reference</returns>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    public ValueRef Pointer();
}