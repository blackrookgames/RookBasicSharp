using System;

namespace RookBasicSharp;

public static partial class BuiltIns
{
    /// <summary>PI constant</summary>
    [BuiltIn("PI")]
    public static Value Pi { get; } = new((decimal)Math.PI);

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
        BasicException.AssertArgCount(context, 1);
        BasicException.AssertOutArgCount(context, 1);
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
        BasicException.AssertArgRange(context, min: 2);
        BasicException.AssertOutArgCount(context, 1);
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
        BasicException.AssertArgRange(context, min: 2);
        BasicException.AssertOutArgCount(context, 1);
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
        BasicException.AssertArgCount(context, 1);
        BasicException.AssertOutArgCount(context, 1);
        context.Output[0].Value = new Value(context.Input[0].AsReal() == 0 ? 1 : 0);
    }

    #endregion
}