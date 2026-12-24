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
        IReadOnlyList<ValueRef> output) :
        ICallableScope
    {
        #region properties

        public ScopeDef Def { get; } = def;
        public IReadOnlyList<Value> Input { get; } = input;
        public IReadOnlyList<ValueRef> Output { get; } = output;
        public QuickStack<LineColumnCoord> SubStack { get; } = new();
        public QuickStack<LoopItem> LoopStack { get; } = new();
        public DataReader DataReader { get; } = new(def.DataEntries);

        #endregion

        #region ICallableScope

        IROVariableCollection ICallableScope.Variables => Def.Context.f_Variables;
        IROCallableCollection ICallableScope.Callables => Def.Context.f_Callables;
        IROLabelCollection ICallableScope.Labels => Def.Labels;

        #endregion
    }
}