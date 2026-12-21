using System.Collections.Generic;

namespace RookBasicSharp;

internal partial class InterpreterContext
{
    /// <remarks>
    ///     Assume
    ///     <br/>- <paramref name="added"/> is not null
    ///     <br/>- <paramref name="removed"/> is not null
    /// </remarks>
    private readonly struct PushInfoItem<T>(IReadOnlyList<T> added, IReadOnlyList<T> removed)
    {
        /// <summary>Items added during push</summary>
        public IReadOnlyList<T> Added { get; } = added;

        /// <summary>Items removed during push</summary>
        public IReadOnlyList<T> Removed { get; } = removed;
    }

    private readonly struct PushInfo(
        PushInfoItem<Variable> variables, PushInfoItem<Callable> callables)
    {
        /// <summary>Variables added/removed during push</summary>
        public PushInfoItem<Variable> Variables { get; } = variables;
        
        /// <summary>Commands/functions added/removed during push</summary>
        public PushInfoItem<Callable> Callables { get; } = callables;
    }
}