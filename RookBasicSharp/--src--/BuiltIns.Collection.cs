using System;

namespace RookBasicSharp;

public static partial class BuiltIns
{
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
        BasicException.AssertArgRange(context, min: 1, max: 2);
        BasicException.AssertOutArgCount(context, 1);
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
        BasicException.AssertArgCount(context, 2);
        BasicException.AssertOutArgCount(context, 0);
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
        BasicException.AssertArgCount(context, 3);
        BasicException.AssertOutArgCount(context, 0);
        var array = context.Input[0].AsArray();
        var index = CmdFuncUtil.ConvertToInt(context.Input[1]);
        BasicException.AssertIndexRange(index, array.Length);
        array.Insert(index, context.Input[2]);
    }

    #endregion
    
    #region POP

    private static Value MM_Pop(ICallableActionContext context)
    {
        BasicException.AssertArgRange(context, min: 1, max: 2);
        // Get array
        var array = context.Input[0].AsArray();
        // Get index
        int index;
        if (context.Input.Count > 1)
        {
            index = CmdFuncUtil.ConvertToInt(context.Input[1]);
            BasicException.AssertIndexRange(index, array.Length);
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
        BasicException.AssertOutArgCount(context, 1);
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
        BasicException.AssertOutArgCount(context, 0);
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
        BasicException.AssertArgCount(context, 1);
        BasicException.AssertOutArgCount(context, 0);
        context.Input[0].AsArray().Clear();
    }

    #endregion
}