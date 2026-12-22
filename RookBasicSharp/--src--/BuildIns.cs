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
    
    #region STR

    /// <summary>STR function</summary>
    /// <param name="context">Function context</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    [BuiltIn("STR", 1, 1)]
    public static void Str(ICallableActionContext context)
    {
        CmdFuncUtil.CheckArgCount(context, 1);
        CmdFuncUtil.CheckOutArgCount(context, 1);
        context.Output[0].Value = context.Input[0].Convert(ValueType.String);
    }

    #endregion

    #region NUM

    /// <summary>NUM function</summary>
    /// <param name="context">Function context</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    [BuiltIn("NUM", 1, 1)]
    public static void Num(ICallableActionContext context)
    {
        CmdFuncUtil.CheckArgCount(context, 1);
        CmdFuncUtil.CheckOutArgCount(context, 1);
        context.Output[0].Value = context.Input[0].Convert(ValueType.Real);
    }

    #endregion

    #region ISSTR

    /// <summary>ISSTR function</summary>
    /// <param name="context">Function context</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    [BuiltIn("ISSTR", 1, 1)]
    public static void IsStr(ICallableActionContext context)
    {
        CmdFuncUtil.CheckArgCount(context, 1);
        CmdFuncUtil.CheckOutArgCount(context, 1);
        context.Output[0].Value = new Value(context.Input[0].Type == ValueType.String);
    }

    #endregion

    #region ISNUM

    /// <summary>ISNUM function</summary>
    /// <param name="context">Function context</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    [BuiltIn("ISNUM", 1, 1)]
    public static void IsNum(ICallableActionContext context)
    {
        CmdFuncUtil.CheckArgCount(context, 1);
        CmdFuncUtil.CheckOutArgCount(context, 1);
        context.Output[0].Value = new Value(context.Input[0].Type == ValueType.Real);
    }

    #endregion

    #region ISARR

    /// <summary>ISARR function</summary>
    /// <param name="context">Function context</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    [BuiltIn("ISARR", 1, 1)]
    public static void IsArr(ICallableActionContext context)
    {
        CmdFuncUtil.CheckArgCount(context, 1);
        CmdFuncUtil.CheckOutArgCount(context, 1);
        context.Output[0].Value = new Value(context.Input[0].Type == ValueType.Array);
    }

    #endregion

    #region ABS

    /// <summary>ABS function</summary>
    /// <param name="context">Function context</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    [BuiltIn("ABS", 1, 1)]
    public static void Abs(ICallableActionContext context)
    {
        CmdFuncUtil.CheckArgCount(context, 1);
        CmdFuncUtil.CheckOutArgCount(context, 1);
        context.Output[0].Value = new Value(Math.Abs(context.Input[0].AsReal()));
    }

    #endregion

    #region MIN

    /// <summary>MIN function</summary>
    /// <param name="context">Function context</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    [BuiltIn("MIN", -1, 1)]
    public static void Min(ICallableActionContext context)
    {
        CmdFuncUtil.CheckArgRange(context, min: 2);
        CmdFuncUtil.CheckOutArgCount(context, 1);
        decimal min = Math.Min(context.Input[0].AsReal(), context.Input[1].AsReal());
        for (int i = 2; i < context.Input.Count; ++i)
            min = Math.Min(min, context.Input[i].AsReal());
        context.Output[0].Value = new Value(min);
    }

    #endregion

    #region MAX

    /// <summary>MAX function</summary>
    /// <param name="context">Function context</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    [BuiltIn("MAX", -1, 1)]
    public static void Max(ICallableActionContext context)
    {
        CmdFuncUtil.CheckArgRange(context, min: 2);
        CmdFuncUtil.CheckOutArgCount(context, 1);
        decimal max = Math.Max(context.Input[0].AsReal(), context.Input[1].AsReal());
        for (int i = 2; i < context.Input.Count; ++i)
            max = Math.Max(max, context.Input[i].AsReal());
        context.Output[0].Value = new Value(max);
    }

    #endregion

    #region NOT

    /// <summary>NOT function</summary>
    /// <param name="context">Function context</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    [BuiltIn("NOT", 1, 1)]
    public static void Not(ICallableActionContext context)
    {
        CmdFuncUtil.CheckArgCount(context, 1);
        CmdFuncUtil.CheckOutArgCount(context, 1);
        context.Output[0].Value = new Value(context.Input[0].AsReal() == 0 ? 1 : 0);
    }

    #endregion

    #region LEN

    /// <summary>LEN function</summary>
    /// <param name="context">Function context</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    [BuiltIn("LEN", -1, 1)]
    public static void Len(ICallableActionContext context)
    {
        CmdFuncUtil.CheckArgRange(context, min: 1, max: 2);
        CmdFuncUtil.CheckOutArgCount(context, 1);
        if (context.Input.Count > 1)
        {
            var index = CmdFuncUtil.ConvertToInt(context.Input[1]);
            context.Output[0].Value = context.Input[0].DimLength(index);
        }
        else
        {
            context.Output[0].Value = context.Input[0].Length();
        }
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
    [BuiltIn("PUSH", 2, 0)]
    public static void Push(ICallableActionContext context)
    {
        CmdFuncUtil.CheckArgCount(context, 2);
        CmdFuncUtil.CheckOutArgCount(context, 0);
        context.Input[0].AsArray().Add(context.Input[1]);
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
    [BuiltIn("INSERT", 3, 0)]
    public static void Insert(ICallableActionContext context)
    {
        CmdFuncUtil.CheckArgCount(context, 3);
        CmdFuncUtil.CheckOutArgCount(context, 0);
        var array = context.Input[0].AsArray();
        var index = CmdFuncUtil.ConvertToInt(context.Input[1]);
        CmdFuncUtil.CheckIndexRange(index, array.Length);
        array.Insert(index, context.Input[2]);
    }

    #endregion
    
    #region POP

    private static Value MM_Pop(ICallableActionContext context)
    {
        CmdFuncUtil.CheckArgRange(context, min: 1, max: 2);
        // Get array
        var array = context.Input[0].AsArray();
        // Get index
        int index;
        if (context.Input.Count > 1)
        {
            index = CmdFuncUtil.ConvertToInt(context.Input[1]);
            CmdFuncUtil.CheckIndexRange(index, array.Length);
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

    /// <summary>POP command</summary>
    /// <param name="context">Command context</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    [BuiltIn("POP", -1, 1)]
    public static void Pop(ICallableActionContext context)
    {
        CmdFuncUtil.CheckOutArgCount(context, 1);
        context.Output[0].Value = MM_Pop(context);
    }

    /// <summary>POP function</summary>
    /// <param name="context">Function context</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    [BuiltIn("POP", -1, 0)]
    public static void Pop_Func(ICallableActionContext context)
    {
        CmdFuncUtil.CheckOutArgCount(context, 0);
        MM_Pop(context);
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
    [BuiltIn("ERASE", 1, 0)]
    public static void Erase(ICallableActionContext context)
    {
        CmdFuncUtil.CheckArgCount(context, 1);
        CmdFuncUtil.CheckOutArgCount(context, 0);
        context.Input[0].AsArray().Clear();
    }

    #endregion

    #region ARGV

    /// <summary>ARGV function</summary>
    /// <param name="context">Function context</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    [BuiltIn("ARGV", 1, 1)]
    public static void ArgV(ICallableActionContext context)
    {
        CmdFuncUtil.CheckArgCount(context, 1);
        CmdFuncUtil.CheckOutArgCount(context, 1);
        var index = CmdFuncUtil.ConvertToInt(context.Input[0]);
        CmdFuncUtil.CheckIndexRange(index, context.Scope.Input.Count - 1);
        context.Output[0].Value = context.Scope.Input[index];
    }

    #endregion
    
    #region ARGC

    /// <summary>ARGC function</summary>
    /// <param name="context">Function context</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    [BuiltIn("ARGC", 0, 1)]
    public static void ArgC(ICallableActionContext context)
    {
        CmdFuncUtil.CheckArgCount(context, 0);
        CmdFuncUtil.CheckOutArgCount(context, 1);
        context.Output[0].Value = new(context.Scope.Input.Count);
    }

    #endregion
    
    #region OUTV

    /// <summary>OUTV command</summary>
    /// <param name="context">Function context</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    [BuiltIn("OUTV", 2, 0)]
    public static void OutV(ICallableActionContext context)
    {
        CmdFuncUtil.CheckArgCount(context, 2);
        CmdFuncUtil.CheckOutArgCount(context, 0);
        var index = CmdFuncUtil.ConvertToInt(context.Input[0]);
        CmdFuncUtil.CheckIndexRange(index, context.Scope.Output.Count - 1);
        context.Scope.Output[index].Value = context.Input[1];
    }

    #endregion
    
    #region OUTC

    /// <summary>OUTC function</summary>
    /// <param name="context">Function context</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    [BuiltIn("OUTC", 0, 1)]
    public static void OutC(ICallableActionContext context)
    {
        CmdFuncUtil.CheckArgCount(context, 0);
        CmdFuncUtil.CheckOutArgCount(context, 1);
        context.Output[0].Value = new(context.Scope.Output.Count);
    }

    #endregion
}