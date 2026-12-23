using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace RookBasicSharp;

public partial class BasicException
{
    #region AssertArgCount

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
    public static void AssertArgCount(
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
    public static void AssertArgCount(
        ICallableActionContext context, int exact, 
        [CallerArgumentExpression(nameof(context))] string? contextParam = null)
    {
        try
        { AssertArgCount(context.Input, exact); }
        catch when (context is null)
        { throw new ArgumentNullException(contextParam); }
    }

    #endregion

    #region AssertArgRange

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
    public static void AssertArgRange(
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
    public static void AssertArgRange(
        ICallableActionContext context, int min = 0, int max = int.MaxValue,
        [CallerArgumentExpression(nameof(context))] string? contextParam = null)
    {
        try
        { AssertArgRange(context.Input, min: min, max: max); }
        catch when (context is null)
        { throw new ArgumentNullException(contextParam); }
    }

    #endregion

    #region AssertOutArgCount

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
    public static void AssertOutArgCount(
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
    public static void AssertOutArgCount(
        ICallableActionContext context, int exact, 
        [CallerArgumentExpression(nameof(context))] string? contextParam = null)
    {
        try
        { AssertOutArgCount(context.Output, exact); }
        catch when (context is null)
        { throw new ArgumentNullException(contextParam); }
    }

    #endregion

    #region AssertOutArgRange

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
    public static void AssertOutArgRange(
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
    public static void AssertOutArgRange(
        ICallableActionContext context, int min = 0, int max = int.MaxValue,
        [CallerArgumentExpression(nameof(context))] string? contextParam = null)
    {
        try
        { AssertOutArgRange(context.Output, min: min, max: max); }
        catch when (context is null)
        { throw new ArgumentNullException(contextParam); }
    }

    #endregion

    #region AssertIndexRange

    /// <summary>
    ///     Asserts <paramref name="index"/> is between 
    ///     zero and <paramref name="max"/>
    /// </summary>
    /// <param name="index">Index</param>
    /// <param name="max">Maximum</param>
    /// <exception cref="BasicException">
    ///     Assertion failed
    /// </exception>
    public static void AssertIndexRange(int index, int max)
    {
        AssertIndexRange(index, 0, max);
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
    public static void AssertIndexRange(int index, int min, int max)
    {
        if (index >= min && index <= max) return;
        throw new BasicException("Index out of range.");
    }
    
    #endregion
}