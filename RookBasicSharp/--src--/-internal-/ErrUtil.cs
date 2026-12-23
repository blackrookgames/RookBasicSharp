using System;
using System.Collections.Generic;
using System.Linq;

namespace RookBasicSharp;

internal static class ErrUtil
{
    /// <summary>Executes an action</summary>
    /// <param name="token">Related token</param>
    /// <param name="action">Action to execute</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="action"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    public static void Run(Token token, Action action)
    {
        ArgumentNullException.ThrowIfNull(action);
        try
        { action(); }
        catch (BasicException e) when (e.Line <= 0)
        { throw new BasicException(e.BaseMessage, token.Location); }
    }

    /// <summary>Calls a function</summary>
    /// <param name="token">Related token</param>
    /// <param name="func">Function to call</param>
    /// <returns>Return value of function</returns>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="func"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    public static T Call<T>(Token token, Func<T> func)
    {
        ArgumentNullException.ThrowIfNull(func);
        try
        { return func(); }
        catch (BasicException e) when (e.Line <= 0)
        { throw new BasicException(e.BaseMessage, token.Location); }
    }

    /// <summary>
    ///     Asserts that the current token in the lexical analyzer matches the specified type
    /// </summary>
    /// <param name="lexer">Lexical analyzer</param>
    /// <param name="type">Target type</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="lexer"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     No match
    /// </exception>
    public static void Match(Lexer lexer, TokenType type)
    {
        ArgumentNullException.ThrowIfNull(lexer);
        if (lexer.Current.Type == type) return;
        throw BadMatch(lexer.Current, [type]);
    }

    /// <summary>
    ///     Asserts that the current token in the lexical analyzer matches one of the 
    ///     acceptable types
    /// </summary>
    /// <param name="lexer">Lexical analyzer</param>
    /// <param name="type0">Acceptable type 0</param>
    /// <param name="type1">Acceptable type 1</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="lexer"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     No match
    /// </exception>
    public static void Match(Lexer lexer, TokenType type0, TokenType type1)
    {
        ArgumentNullException.ThrowIfNull(lexer);
        if (lexer.Current.Type == type0) return;
        if (lexer.Current.Type == type1) return;
        throw BadMatch(lexer.Current, [type0, type1]);
    }

    /// <summary>
    ///     Asserts that the current token in the lexical analyzer matches one of the 
    ///     acceptable types
    /// </summary>
    /// <param name="lexer">Lexical analyzer</param>
    /// <param name="type0">Acceptable type 0</param>
    /// <param name="type1">Acceptable type 1</param>
    /// <param name="type2">Acceptable type 2</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="lexer"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     No match
    /// </exception>
    public static void Match(Lexer lexer, TokenType type0, TokenType type1, TokenType type2)
    {
        ArgumentNullException.ThrowIfNull(lexer);
        if (lexer.Current.Type == type0) return;
        if (lexer.Current.Type == type1) return;
        if (lexer.Current.Type == type2) return;
        throw BadMatch(lexer.Current, [type0, type1, type2]);
    }

    /// <summary>
    ///     Asserts that the current token in the lexical analyzer is an EOL or colon
    /// </summary>
    /// <param name="lexer">Lexical analyzer</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="lexer"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     No match
    /// </exception>
    public static void MatchEOLOrColon(Lexer lexer)
    {
        ArgumentNullException.ThrowIfNull(lexer);
        if (lexer.Current.IsEOLOrColon()) return;
        throw BadMatch(lexer.Current, [TokenType.NewLine, TokenType.Colon]);
    }

    /// <summary>Creates a <see cref="BasicException"/> about an unexpected token</summary>
    /// <param name="token">Unexpected token</param>
    /// <returns>Created <see cref="BasicException"/></returns>
    public static BasicException Unexpected(Token token)
    {
        return new BasicException($"Unexpected {token.Type.UpCase()}.", token.Location);
    }

    /// <summary>Creates a <see cref="BasicException"/> about a token that doesn't match</summary>
    /// <param name="token">Token</param>
    /// <param name="types">Acceptable types</param>
    /// <returns>Created <see cref="BasicException"/></returns>
    public static BasicException BadMatch(Token token, IReadOnlyCollection<TokenType> types)
    {
        if (types is null)
            return Unexpected(token);
        if (types.Count == 0)
            return Unexpected(token);
        return new(string.Format("Expected {0}; got {1}.",
            LingUtil.Connect([..types.Select(t => t.UpCase())], "or"),
            token.Type.UpCase()
            ), token.Location);
    }

    /// <summary>Creates a <see cref="BasicException"/> about a numeric overflow</summary>
    /// <param name="token">Related token</param>
    /// <returns>Created <see cref="BasicException"/></returns>
    public static BasicException NumOverflow(Token token)
    {
        return new BasicException("Numeric overflow.", token.Location);
    }

    /// <summary>Creates a <see cref="BasicException"/> about not receiving a number</summary>
    /// <param name="token">Related token</param>
    /// <returns>Created <see cref="BasicException"/></returns>
    public static BasicException ExpectedNumber(Token token)
    {
        return new BasicException("Expected a number.", token.Location);
    }

    /// <summary>Creates a <see cref="BasicException"/> about an declared variable</summary>
    /// <param name="token">Related token</param>
    /// <returns>Created <see cref="BasicException"/></returns>
    public static BasicException UndeclaredVar(Token token)
    {
        return new($"Undeclared variable: {token.Operand}", token.Location);
    }

    /// <summary>Creates a <see cref="BasicException"/> about a mismatched value type</summary>
    /// <param name="token">Related token</param>
    /// <param name="expected">Correct type</param>
    /// <param name="got">Received type</param>
    /// <returns>Created <see cref="BasicException"/></returns>
    public static BasicException WrongValueType(Token token, ValueType expected, ValueType got)
    {
        return new($"Expected a {expected} type; got {got}.", token.Location);
    }
}