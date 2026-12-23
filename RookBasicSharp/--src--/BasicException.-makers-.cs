using System;
using System.Collections.Generic;
using System.Linq;

namespace RookBasicSharp;

public partial class BasicException
{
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