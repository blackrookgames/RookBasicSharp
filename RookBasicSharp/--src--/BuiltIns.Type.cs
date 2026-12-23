using System;

namespace RookBasicSharp;

public static partial class BuiltIns
{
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
        BasicException.AssertArgCount(context, 1);
        BasicException.AssertOutArgCount(context, 1);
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
        BasicException.AssertArgCount(context, 1);
        BasicException.AssertOutArgCount(context, 1);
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
        BasicException.AssertArgCount(context, 1);
        BasicException.AssertOutArgCount(context, 1);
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
        BasicException.AssertArgCount(context, 1);
        BasicException.AssertOutArgCount(context, 1);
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
        BasicException.AssertArgCount(context, 1);
        BasicException.AssertOutArgCount(context, 1);
        context.Output[0].Value = new Value(context.Input[0].Type == ValueType.Array);
    }

    #endregion
}