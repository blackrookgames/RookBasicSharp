using System;
using System.Runtime.CompilerServices;

namespace RookBasicSharp;

/// <summary>Useful utility for developing BASIC functions</summary>
public static class FunctionUtil
{
    /// <summary>Asserts the argument count equals an exact number</summary>
    /// <param name="context">Function context</param>
    /// <param name="exact">Required argument count</param>
    /// <param name="contextParam">Context parameter name</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     Assertion failed
    /// </exception>
    public static void CheckArgCount(
        IInterpreterFunctionContext context, int exact, 
        [CallerArgumentExpression(nameof(context))] string? contextParam = null)
    {
        try
        {
            if (context.Arguments.Count == exact) return;
            throw new BasicException(
                string.Format("Expected {0} argument{1}; got {2}.",
                exact,
                (exact == 1) ? "" : "s",
                context.Arguments.Count));
        }
        catch when (context is null)
        { throw new ArgumentNullException(contextParam); }
    }

    /// <summary>Asserts the argument count is within the specified range</summary>
    /// <param name="context">Function context</param>
    /// <param name="min">Minimum number of arguments</param>
    /// <param name="max">Maximum number of arguments</param>
    /// <param name="contextParam">Context parameter name</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     Assertion failed
    /// </exception>
    public static void CheckArgRange(
        IInterpreterFunctionContext context, int min = 0, int max = int.MaxValue,
        [CallerArgumentExpression(nameof(context))] string? contextParam = null)
    {
        try
        {
            if (context.Arguments.Count < min)
            {
                throw new BasicException(
                    string.Format("Expected at least {0} argument{1}; got {2}.",
                    min,
                    (min == 1) ? "" : "s",
                    context.Arguments.Count));
            }
            if (context.Arguments.Count > max)
            {
                throw new BasicException(
                    string.Format("Expected no more than {0} argument{1}; got {2}.",
                    max,
                    (max == 1) ? "" : "s",
                    context.Arguments.Count));
            }
        }
        catch when (context is null)
        { throw new ArgumentNullException(contextParam); }
    }
}