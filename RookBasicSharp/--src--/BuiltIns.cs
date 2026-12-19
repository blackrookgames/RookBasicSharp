using System;

namespace RookBasicSharp;

/// <summary>Built-in BASIC commands and functions</summary>
public static class BuiltIns
{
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
    [BuiltIn("ASSERT")]
    public static void Assert(IInterpreterCommandSkipContext context)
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
    [BuiltIn("PRINT")]
    public static void Print(IInterpreterCommandSkipContext context)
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
    public static void Input(IInterpreterCommandContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        while (true)
        {
            context.Match(TokenType.Identifier);
            var valueRef = context.Variables.GetOrCreate(context.Lexer.Current.Operand);
            string? input = context.InStream.ReadLine();

            // try to parse as decimal, if failed read value as string
            if (Value.TryParseReal(input, out Value d))
                valueRef.Value = d;
            else
                valueRef.Value = new($"{input}");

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
    public static void Input(IInterpreterCommandSkipContext context)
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
    
    #region STR

    /// <summary>STR function</summary>
    /// <param name="context">Function context</param>
    /// <returns>Input converted to string</returns>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    [BuiltIn("STR")]
    public static Value Str(IInterpreterFunctionContext context)
    {
        CmdFuncUtil.CheckArgCount(context, 1);
        return context.Arguments[0].Convert(ValueType.String);
    }

    #endregion

    #region NUM

    /// <summary>NUM function</summary>
    /// <param name="context">Function context</param>
    /// <returns>Input converted to number</returns>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    [BuiltIn("NUM")]
    public static Value Num(IInterpreterFunctionContext context)
    {
        CmdFuncUtil.CheckArgCount(context, 1);
        return context.Arguments[0].Convert(ValueType.Real);
    }

    #endregion

    #region ISSTR

    /// <summary>ISSTR function</summary>
    /// <param name="context">Function context</param>
    /// <returns>Whether or not the input is a string</returns>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    [BuiltIn("ISSTR")]
    public static Value IsStr(IInterpreterFunctionContext context)
    {
        CmdFuncUtil.CheckArgCount(context, 1);
        return new(context.Arguments[0].Type == ValueType.String);
    }

    #endregion

    #region ISNUM

    /// <summary>ISNUM function</summary>
    /// <param name="context">Function context</param>
    /// <returns>Whether or not the input is a number</returns>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    [BuiltIn("ISNUM")]
    public static Value IsNum(IInterpreterFunctionContext context)
    {
        CmdFuncUtil.CheckArgCount(context, 1);
        return new(context.Arguments[0].Type == ValueType.Real);
    }

    #endregion

    #region ISARR

    /// <summary>ISARR function</summary>
    /// <param name="context">Function context</param>
    /// <returns>Whether or not the input is an array</returns>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    [BuiltIn("ISARR")]
    public static Value IsArr(IInterpreterFunctionContext context)
    {
        CmdFuncUtil.CheckArgCount(context, 1);
        return new(context.Arguments[0].Type == ValueType.Array);
    }

    #endregion

    #region ABS

    /// <summary>ABS function</summary>
    /// <param name="context">Function context</param>
    /// <returns>Absolute value of input</returns>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    [BuiltIn("ABS")]
    public static Value Abs(IInterpreterFunctionContext context)
    {
        CmdFuncUtil.CheckArgCount(context, 1);
        return new Value(Math.Abs(context.Arguments[0].AsReal()));
    }

    #endregion

    #region MIN

    /// <summary>MIN function</summary>
    /// <param name="context">Function context</param>
    /// <returns>Minimum input value</returns>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    [BuiltIn("MIN")]
    public static Value Min(IInterpreterFunctionContext context)
    {
        CmdFuncUtil.CheckArgRange(context, min: 2);
        decimal min = Math.Min(context.Arguments[0].AsReal(), context.Arguments[1].AsReal());
        for (int i = 2; i < context.Arguments.Count; ++i)
            min = Math.Min(min, context.Arguments[i].AsReal());
        return new Value(min);
    }

    #endregion

    #region MAX

    /// <summary>MAX function</summary>
    /// <param name="context">Function context</param>
    /// <returns>Maximum input value</returns>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    [BuiltIn("MAX")]
    public static Value Max(IInterpreterFunctionContext context)
    {
        CmdFuncUtil.CheckArgRange(context, min: 2);
        decimal max = Math.Max(context.Arguments[0].AsReal(), context.Arguments[1].AsReal());
        for (int i = 2; i < context.Arguments.Count; ++i)
            max = Math.Max(max, context.Arguments[i].AsReal());
        return new Value(max);
    }

    #endregion

    #region NOT

    /// <summary>NOT function</summary>
    /// <param name="context">Function context</param>
    /// <returns>Inverse of input</returns>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    [BuiltIn("NOT")]
    public static Value Not(IInterpreterFunctionContext context)
    {
        CmdFuncUtil.CheckArgCount(context, 1);
        return new Value(context.Arguments[0].AsReal() == 0 ? 1 : 0);
    }

    #endregion

    #region LEN

    /// <summary>LEN function</summary>
    /// <param name="context">Function context</param>
    /// <returns>Length of input content</returns>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    [BuiltIn("LEN")]
    public static Value Len(IInterpreterFunctionContext context)
    {
        CmdFuncUtil.CheckArgRange(context, min: 1, max: 2);
        if (context.Arguments.Count > 1)
        {
            var index = CmdFuncUtil.ConvertToInt(context.Arguments[1]);
            return context.Arguments[0].DimLength(index);
        }
        return context.Arguments[0].Length();
    }

    #endregion
    
    #region PUSH

    /// <summary>PUSH command</summary>
    /// <param name="context">Command context</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    [BuiltIn("PUSH")]
    public static void Push(IInterpreterCommandContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        (var args, var _)=context.GetArguments();
        CmdFuncUtil.CheckArgCount(args, 2);
        args[0].AsArray().Add(args[1]);
    }

    /// <summary>Skips the PUSH command</summary>
    /// <param name="context">Command context</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    [BuiltIn("PUSH")]
    public static void Push(IInterpreterCommandSkipContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        context.SkipArguments();
    }
    
    #endregion
    
    #region INSERT

    /// <summary>INSERT command</summary>
    /// <param name="context">Command context</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    [BuiltIn("INSERT")]
    public static void Insert(IInterpreterCommandContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        // Get arguments
        (var args, var _)=context.GetArguments();
        CmdFuncUtil.CheckArgCount(args, 3);
        // Get array
        var array = args[0].AsArray();
        // Get index
        var index = CmdFuncUtil.ConvertToInt(args[1]);
        CmdFuncUtil.CheckIndexRange(index, array.Length);
        // Insert
        array.Insert(index, args[2]);
    }

    /// <summary>Skips the INSERT command</summary>
    /// <param name="context">Command context</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    [BuiltIn("INSERT")]
    public static void Insert(IInterpreterCommandSkipContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        context.SkipArguments();
    }
    
    #endregion
    
    #region POP

    /// <summary>POP command</summary>
    /// <param name="context">Command context</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    [BuiltIn("POP")]
    public static void Pop(IInterpreterCommandContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        // Get arguments
        (var args, var _)=context.GetArguments();
        CmdFuncUtil.CheckArgRange(args, min: 1, max: 2);
        // Get array
        var array = args[0].AsArray();
        // Get index
        int index;
        if (args.Count > 1)
        {
            index = CmdFuncUtil.ConvertToInt(args[1]);
            CmdFuncUtil.CheckIndexRange(index, array.Length);
        }
        else
        {
            if (array.Length == 0)
                throw new BasicException("Array is empty.");
            index = array.Length - 1;
        }
        // Pop
        array.Remove(index);
    }

    /// <summary>Skips the POP command</summary>
    /// <param name="context">Command context</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    [BuiltIn("POP")]
    public static void Pop(IInterpreterCommandSkipContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        context.SkipArguments();
    }
    
    /// <summary>POP function</summary>
    /// <param name="context">Function context</param>
    /// <returns>Popgth of input content</returns>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    [BuiltIn("POP")]
    public static Value Pop(IInterpreterFunctionContext context)
    {
        CmdFuncUtil.CheckArgRange(context, min: 1, max: 2);
        // Get array
        var array = context.Arguments[0].AsArray();
        // Get index
        int index;
        if (context.Arguments.Count > 1)
        {
            index = CmdFuncUtil.ConvertToInt(context.Arguments[1]);
            CmdFuncUtil.CheckIndexRange(index, array.Length - 1);
        }
        else
        {
            if (array.Length == 0)
                throw new BasicException("Array is empty.");
            index = array.Length - 1;
        }
        // Pop
        return array.Remove(index);
    }

    #endregion
    
    #region ERASE

    /// <summary>ERASE command</summary>
    /// <param name="context">Command context</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    [BuiltIn("ERASE")]
    public static void Erase(IInterpreterCommandContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        // Get arguments
        (var args, var _)=context.GetArguments();
        CmdFuncUtil.CheckArgCount(args, 1);
        // Clear array
        args[0].AsArray().Clear();
    }

    /// <summary>Skips the ERASE command</summary>
    /// <param name="context">Command context</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    [BuiltIn("ERASE")]
    public static void Erase(IInterpreterCommandSkipContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        context.SkipArguments();
    }
    
    #endregion
}