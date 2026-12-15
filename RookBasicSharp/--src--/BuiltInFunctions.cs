using System;

namespace RookBasicSharp;

/// <summary>Functions initially included when an interpreter instance is created</summary>
public static class BuiltInFunctions
{
    #region methods

    /// <summary>STR function</summary>
    /// <param name="context">Function context</param>
    /// <returns>Input converted to string</returns>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    public static Value Str(IInterpreterFunctionContext context)
    {
        FunctionUtil.CheckArgCount(context, 1);
        return context.Arguments[0].Convert(ValueType.String);
    }

    /// <summary>NUM function</summary>
    /// <param name="context">Function context</param>
    /// <returns>Input converted to number</returns>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    public static Value Num(IInterpreterFunctionContext context)
    {
        FunctionUtil.CheckArgCount(context, 1);
        return context.Arguments[0].Convert(ValueType.Real);
    }

    /// <summary>ISSTR function</summary>
    /// <param name="context">Function context</param>
    /// <returns>Whether or not the input is a string</returns>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    public static Value IsStr(IInterpreterFunctionContext context)
    {
        FunctionUtil.CheckArgCount(context, 1);
        return new(context.Arguments[0].Type == ValueType.String);
    }

    /// <summary>ISNUM function</summary>
    /// <param name="context">Function context</param>
    /// <returns>Whether or not the input is a number</returns>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    public static Value IsNum(IInterpreterFunctionContext context)
    {
        FunctionUtil.CheckArgCount(context, 1);
        return new(context.Arguments[0].Type == ValueType.Real);
    }

    /// <summary>ISSTRARR function</summary>
    /// <param name="context">Function context</param>
    /// <returns>Whether or not the input is a string</returns>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    public static Value IsStrArr(IInterpreterFunctionContext context)
    {
        FunctionUtil.CheckArgCount(context, 1);
        return new(context.Arguments[0].Type == ValueType.StringArray);
    }

    /// <summary>ISNUMARR function</summary>
    /// <param name="context">Function context</param>
    /// <returns>Whether or not the input is a number</returns>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    public static Value IsNumArr(IInterpreterFunctionContext context)
    {
        FunctionUtil.CheckArgCount(context, 1);
        return new(context.Arguments[0].Type == ValueType.RealArray);
    }

    /// <summary>ABS function</summary>
    /// <param name="context">Function context</param>
    /// <returns>Absolute value of input</returns>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    public static Value Abs(IInterpreterFunctionContext context)
    {
        FunctionUtil.CheckArgCount(context, 1);
        return new Value(Math.Abs(context.Arguments[0].AsReal()));
    }

    /// <summary>MIN function</summary>
    /// <param name="context">Function context</param>
    /// <returns>Minimum input value</returns>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    public static Value Min(IInterpreterFunctionContext context)
    {
        FunctionUtil.CheckArgRange(context, min: 2);
        decimal min = Math.Min(context.Arguments[0].AsReal(), context.Arguments[1].AsReal());
        for (int i = 2; i < context.Arguments.Count; ++i)
            min = Math.Min(min, context.Arguments[i].AsReal());
        return new Value(min);
    }

    /// <summary>MAX function</summary>
    /// <param name="context">Function context</param>
    /// <returns>Maximum input value</returns>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    public static Value Max(IInterpreterFunctionContext context)
    {
        FunctionUtil.CheckArgRange(context, min: 2);
        decimal max = Math.Max(context.Arguments[0].AsReal(), context.Arguments[1].AsReal());
        for (int i = 2; i < context.Arguments.Count; ++i)
            max = Math.Max(max, context.Arguments[i].AsReal());
        return new Value(max);
    }

    /// <summary>NOT function</summary>
    /// <param name="context">Function context</param>
    /// <returns>Inverse of input</returns>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    public static Value Not(IInterpreterFunctionContext context)
    {
        FunctionUtil.CheckArgCount(context, 1);
        return new Value(context.Arguments[0].AsReal() == 0 ? 1 : 0);
    }

    #endregion
}