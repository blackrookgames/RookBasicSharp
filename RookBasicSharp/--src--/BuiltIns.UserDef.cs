using System;

namespace RookBasicSharp;

public static partial class BuiltIns
{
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
        BasicException.AssertArgCount(context, 1);
        BasicException.AssertOutArgCount(context, 1);
        var index = CmdFuncUtil.ConvertToInt(context.Input[0]);
        BasicException.AssertIndexRange(index, context.Scope.Input.Count - 1);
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
        BasicException.AssertArgCount(context, 0);
        BasicException.AssertOutArgCount(context, 1);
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
        BasicException.AssertArgCount(context, 2);
        BasicException.AssertOutArgCount(context, 0);
        var index = CmdFuncUtil.ConvertToInt(context.Input[0]);
        BasicException.AssertIndexRange(index, context.Scope.Output.Count - 1);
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
        BasicException.AssertArgCount(context, 0);
        BasicException.AssertOutArgCount(context, 1);
        context.Output[0].Value = new(context.Scope.Output.Count);
    }

    #endregion
}