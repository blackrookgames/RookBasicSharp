using System;

namespace RookBasicSharp;

public partial class BasicException
{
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
}