using System;

namespace RookBasicSharp;

/// <summary>Built-in BASIC commands and functions</summary>
public static partial class BuiltIns
{
    /// <summary>TRUE constant</summary>
    [BuiltIn("TRUE")]
    public static Value True { get; } = Value.True;
    
    /// <summary>FALSE constant</summary>
    [BuiltIn("FALSE")]
    public static Value False { get; } = Value.False;
    
    #region ASSERT

    /// <summary>ASSERT command</summary>
    /// <param name="context">Command context</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    [BuiltIn("ASSERT")]
    public static void Assert(ICallableSpecialContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        bool success = (bool)context.Expression();
        if (success) return;
        throw new BasicException("Assertion fault.");
    }

    /// <summary>Skips the ASSERT command</summary>
    /// <param name="context">Command context</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    [BuiltIn("ASSERT")]
    public static void Assert(ICallableSkipContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        context.SkipExpression();
    }
    
    #endregion

    #region PRINT

    /// <summary>PRINT command</summary>
    /// <param name="context">Command context</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    [BuiltIn("PRINT")]
    public static void Print(ICallableSpecialContext context)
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
                context.Interpreter.OutStream.Write('\t');
            }
            // No!
            else
            {
                context.Interpreter.OutStream.Write(context.Expression().ToString());
            }
        }
        if (newline)
            context.Interpreter.OutStream.WriteLine();
    }
    
    /// <summary>Skips the PRINT command</summary>
    /// <param name="context">Command context</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    [BuiltIn("PRINT")]
    public static void Print(ICallableSkipContext context)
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
    
    #endregion

    #region INPUT

    /// <summary>INPUT command</summary>
    /// <param name="context">Command context</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    [BuiltIn("INPUT")]
    public static void Input(ICallableSpecialContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        while (true)
        {
            context.Match(TokenType.Identifier);

            var @var = context.GetOrCreateVariable(context.Lexer.Current.Operand);
            string? input = context.Interpreter.InStream.ReadLine();

            // try to parse as decimal, if failed read value as string
            if (Value.TryParseReal(input, out Value d))
                @var.ValueRef.Value = d;
            else
                @var.ValueRef.Value = new($"{input}");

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
    [BuiltIn("INPUT")]
    public static void Input(ICallableSkipContext context)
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