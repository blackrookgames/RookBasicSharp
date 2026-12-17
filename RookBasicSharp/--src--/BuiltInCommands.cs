using System;

namespace RookBasicSharp;

/// <summary>Commands initially included when an interpreter instance is created</summary>
public static class BuiltInCommands
{
    #region methods

    /// <summary>ASSERT command</summary>
    /// <param name="context">Command context</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    public static void Assert(IInterpreterCommandContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        bool success = (bool)context.Expression();
        if (success) return;
        throw new BasicException("Assertion fault.", context.Keyword.Location);
    }

    /// <summary>Skips the ASSERT command</summary>
    /// <param name="context">Command context</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    public static void SkipAssert(IInterpreterCommandSkipContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        context.SkipExpression();
    }
    
    /// <summary>PRINT command</summary>
    /// <param name="context">Command context</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    public static void Print(IInterpreterCommandContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        bool newline = true;
        while (!context.Lexer.Current.IsEOLOrColon())
        {
            // Is this a semicolon
            if (context.Lexer.Current.Type == TokenType.Semicolon)
            {
                context.Lexer.Next();
                if (context.Lexer.Current.IsEOLOrColon())
                {
                    newline = false;
                    break;
                }
            }
            // No! Is this a comma
            else if (context.Lexer.Current.Type == TokenType.Comma)
            {
                context.Lexer.Next();
                context.OutStream.Write('\t');
            }
            // No!
            else
            {
                context.OutStream.Write(context.Expression().ToString());
            }
        }
        if (newline)
            context.OutStream.WriteLine();
    }
    
    /// <summary>Skips the PRINT command</summary>
    /// <param name="context">Command context</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    public static void SkipPrint(IInterpreterCommandSkipContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        while (!context.Lexer.Current.IsEOLOrColon())
        {
            // Is this a semicolon
            if (context.Lexer.Current.Type == TokenType.Semicolon)
            {
                context.Lexer.Next();
                if (context.Lexer.Current.IsEOLOrColon())
                {
                    break;
                }
            }
            // No! Is this a comma
            else if (context.Lexer.Current.Type == TokenType.Comma)
            {
                context.Lexer.Next();
            }
            // No!
            else
            {
                context.SkipExpression();
            }
        }
    }
    
    /// <summary>INPUT command</summary>
    /// <param name="context">Command context</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    public static void Input(IInterpreterCommandContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        while (true)
        {
            context.Match(TokenType.Identifier);
            context.Variables.Set(context.Lexer.Current.Operand, new Value());
            string? input = context.InStream.ReadLine();

            // try to parse as decimal, if failed read value as string
            if (Value.TryParseReal(input, out Value d))
                context.Variables.Set(context.Lexer.Current.Operand, d);
            else
                context.Variables.Set(context.Lexer.Current.Operand, new Value($"{input}"));

            context.Lexer.Next();
            if (context.Lexer.Current.Type != TokenType.Comma) break;
            context.Lexer.Next();
        }
    }

    /// <summary>Skips the INPUT command</summary>
    /// <param name="context">Command context</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    public static void SkipInput(IInterpreterCommandSkipContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        while (true)
        {
            context.Match(TokenType.Identifier);
            context.Lexer.Next();
            if (context.Lexer.Current.Type != TokenType.Comma) break;
            context.Lexer.Next();
        }
    }

    #endregion
}