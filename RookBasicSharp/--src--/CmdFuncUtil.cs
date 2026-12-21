using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace RookBasicSharp;

/// <summary>Useful utility for developing BASIC commands and functions</summary>
public static class CmdFuncUtil
{
    #region CheckArgCount

    /// <summary>Asserts the argument count equals an exact number</summary>
    /// <param name="args">Argument collection</param>
    /// <param name="exact">Required argument count</param>
    /// <param name="argsParam">Argument collection parameter name</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="args"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     Assertion failed
    /// </exception>
    public static void CheckArgCount(
        IReadOnlyCollection<Value> args, int exact, 
        [CallerArgumentExpression(nameof(args))] string? argsParam = null)
    {
        try
        {
            if (args.Count == exact) return;
            throw new BasicException(
                string.Format("Expected {0} argument{1}; got {2}.",
                exact,
                (exact == 1) ? "" : "s",
                args.Count));
        }
        catch when (args is null)
        { throw new ArgumentNullException(argsParam); }
    }

    /// <summary>Asserts the input argument count equals an exact number</summary>
    /// <param name="context">Callable action context</param>
    /// <param name="exact">Required input argument count</param>
    /// <param name="contextParam">Callable action context parameter name</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     Assertion failed
    /// </exception>
    public static void CheckArgCount(
        ICallableActionContext context, int exact, 
        [CallerArgumentExpression(nameof(context))] string? contextParam = null)
    {
        try
        { CheckArgCount(context.Input, exact); }
        catch when (context is null)
        { throw new ArgumentNullException(contextParam); }
    }

    #endregion

    #region CheckArgRange

    /// <summary>Asserts the argument count is within the specified range</summary>
    /// <param name="args">Argument collection</param>
    /// <param name="min">Minimum number of arguments</param>
    /// <param name="max">Maximum number of arguments</param>
    /// <param name="argsParam">Argument collection parameter name</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="args"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     Assertion failed
    /// </exception>
    public static void CheckArgRange(
        IReadOnlyCollection<Value> args, int min = 0, int max = int.MaxValue,
        [CallerArgumentExpression(nameof(args))] string? argsParam = null)
    {
        try
        {
            if (args.Count < min)
            {
                throw new BasicException(
                    string.Format("Expected at least {0} argument{1}; got {2}.",
                    min,
                    (min == 1) ? "" : "s",
                    args.Count));
            }
            if (args.Count > max)
            {
                throw new BasicException(
                    string.Format("Expected no more than {0} argument{1}; got {2}.",
                    max,
                    (max == 1) ? "" : "s",
                    args.Count));
            }
        }
        catch when (args is null)
        { throw new ArgumentNullException(argsParam); }
    }

    /// <summary>Asserts the argument count is within the specified range</summary>
    /// <param name="context">Callable action context</param>
    /// <param name="min">Minimum number of arguments</param>
    /// <param name="max">Maximum number of arguments</param>
    /// <param name="contextParam">Callable action context parameter name</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     Assertion failed
    /// </exception>
    public static void CheckArgRange(
        ICallableActionContext context, int min = 0, int max = int.MaxValue,
        [CallerArgumentExpression(nameof(context))] string? contextParam = null)
    {
        try
        { CheckArgRange(context.Input, min: min, max: max); }
        catch when (context is null)
        { throw new ArgumentNullException(contextParam); }
    }

    #endregion

    #region CheckOutArgCount

    /// <summary>Asserts the output argument count equals an exact number</summary>
    /// <param name="args">Argument collection</param>
    /// <param name="exact">Required output argument count</param>
    /// <param name="argsParam">Argument collection parameter name</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="args"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     Assertion failed
    /// </exception>
    public static void CheckOutArgCount(
        IReadOnlyCollection<ValueRef> args, int exact, 
        [CallerArgumentExpression(nameof(args))] string? argsParam = null)
    {
        try
        {
            if (args.Count == exact) return;
            throw new BasicException(
                string.Format("Expected {0} output argument{1}; got {2}.",
                exact,
                (exact == 1) ? "" : "s",
                args.Count));
        }
        catch when (args is null)
        { throw new ArgumentNullException(argsParam); }
    }

    /// <summary>Asserts the input output argument count equals an exact number</summary>
    /// <param name="context">Callable action context</param>
    /// <param name="exact">Required input output argument count</param>
    /// <param name="contextParam">Callable action context parameter name</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     Assertion failed
    /// </exception>
    public static void CheckOutArgCount(
        ICallableActionContext context, int exact, 
        [CallerArgumentExpression(nameof(context))] string? contextParam = null)
    {
        try
        { CheckOutArgCount(context.Output, exact); }
        catch when (context is null)
        { throw new ArgumentNullException(contextParam); }
    }

    #endregion

    #region CheckOutArgRange

    /// <summary>Asserts the output argument count is within the specified range</summary>
    /// <param name="args">Argument collection</param>
    /// <param name="min">Minimum number of output arguments</param>
    /// <param name="max">Maximum number of output arguments</param>
    /// <param name="argsParam">Argument collection parameter name</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="args"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     Assertion failed
    /// </exception>
    public static void CheckOutArgRange(
        IReadOnlyCollection<ValueRef> args, int min = 0, int max = int.MaxValue,
        [CallerArgumentExpression(nameof(args))] string? argsParam = null)
    {
        try
        {
            if (args.Count < min)
            {
                throw new BasicException(
                    string.Format("Expected at least {0} output argument{1}; got {2}.",
                    min,
                    (min == 1) ? "" : "s",
                    args.Count));
            }
            if (args.Count > max)
            {
                throw new BasicException(
                    string.Format("Expected no more than {0} output argument{1}; got {2}.",
                    max,
                    (max == 1) ? "" : "s",
                    args.Count));
            }
        }
        catch when (args is null)
        { throw new ArgumentNullException(argsParam); }
    }

    /// <summary>Asserts the output argument count is within the specified range</summary>
    /// <param name="context">Callable action context</param>
    /// <param name="min">Minimum number of output arguments</param>
    /// <param name="max">Maximum number of output arguments</param>
    /// <param name="contextParam">Callable action context parameter name</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     Assertion failed
    /// </exception>
    public static void CheckOutArgRange(
        ICallableActionContext context, int min = 0, int max = int.MaxValue,
        [CallerArgumentExpression(nameof(context))] string? contextParam = null)
    {
        try
        { CheckOutArgRange(context.Output, min: min, max: max); }
        catch when (context is null)
        { throw new ArgumentNullException(contextParam); }
    }

    #endregion

    #region CheckIndexRange

    /// <summary>
    ///     Asserts <paramref name="index"/> is between 
    ///     zero and <paramref name="max"/>
    /// </summary>
    /// <param name="index">Index</param>
    /// <param name="max">Maximum</param>
    /// <exception cref="BasicException">
    ///     Assertion failed
    /// </exception>
    public static void CheckIndexRange(int index, int max)
    {
        CheckIndexRange(index, 0, max);
    }

    /// <summary>
    ///     Asserts <paramref name="index"/> is between 
    ///     <paramref name="min"/> and <paramref name="max"/>
    /// </summary>
    /// <param name="index">Index</param>
    /// <param name="min">Minimum</param>
    /// <param name="max">Maximum</param>
    /// <exception cref="BasicException">
    ///     Assertion failed
    /// </exception>
    public static void CheckIndexRange(int index, int min, int max)
    {
        if (index >= min && index <= max) return;
        throw new BasicException("Index out of range.");
    }
    
    #endregion

    #region ConvertToInt

    /// <summary>Converts a value to a C# integer</summary>
    /// <param name="input">Input value</param>
    /// <returns>C# integer</returns>
    /// <exception cref="BasicException">
    ///     <paramref name="input"/> could not be converted to a C# integer
    /// </exception>
    public static int ConvertToInt(Value input)
    {
        // Round
        var rawValue = Math.Round(input.AsReal());
        // Cast
        try
        {
            var value = (int)rawValue;
            if (value == rawValue) return value;
        }
        catch { }
        throw new BasicException("Overflow error.");
    }

    #endregion

}