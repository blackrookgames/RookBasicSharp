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
    ///     Assertion error
    /// </exception>
    public static void Assert(IInterpreterCommandContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        bool success = context.Expression().BinOp(new Value(0), TokenType.Equal).Real != 1;
        if (success) return;
        throw new BasicException("Assertion fault.", context.Keyword.Location);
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
        while (!context.LastToken.IsEOLOrColon())
        {
            // Is this a semicolon
            if (context.LastToken.Type == TokenType.Semicolon)
            {
                context.GetNextToken();
                if (context.LastToken.IsEOLOrColon())
                {
                    newline = false;
                    break;
                }
            }
            // No! Is this a comma
            else if (context.LastToken.Type == TokenType.Comma)
            {
                context.GetNextToken();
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
            context.Variables.Set(context.LastToken.Operand, new Value());
            string? input = context.InStream.ReadLine();

            // try to parse as decimal, if failed read value as string
            if (Value.TryParseReal(input, out Value d))
                context.Variables.Set(context.LastToken.Operand, d);
            else
                context.Variables.Set(context.LastToken.Operand, new Value($"{input}"));

            context.GetNextToken();
            if (context.LastToken.Type != TokenType.Comma) break;
            context.GetNextToken();
        }
    }

    #endregion
}