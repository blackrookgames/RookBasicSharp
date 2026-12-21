using System;
using System.Collections.Generic;

namespace RookBasicSharp;

internal partial class InterpreterContext
{
    /// <remarks>
    ///     Assume
    ///     <br/>- <paramref name="def"/> is not null
    ///     <br/>- <paramref name="input"/> is not null
    ///     <br/>- <paramref name="output"/> is not null
    /// </remarks>
    private class Scope(ScopeDef def, 
        IReadOnlyList<Value> input, 
        IReadOnlyList<ValueRef> output, 
        PushInfo pushInfo)
    {
        public ScopeDef Def { get; } = def;
        public IReadOnlyList<Value> Input { get; } = input;
        public IReadOnlyList<ValueRef> Output { get; } = output;
        public PushInfo PushInfo { get; } = pushInfo;
        public QuickStack<LineColumnCoord> SubStack { get; } = new();
        public QuickStack<ForStackItem> ForStack { get; } = new();
    }
}