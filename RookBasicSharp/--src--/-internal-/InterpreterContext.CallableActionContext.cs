using System;
using System.Collections.Generic;
using System.IO;

namespace RookBasicSharp;

internal partial class InterpreterContext
{
    /// <remarks>
    ///     Assume
    ///     <br/>- <paramref name="scope"/> is not null
    ///     <br/>- <paramref name="input"/> is not null
    ///     <br/>- <paramref name="output"/> is not null
    /// </remarks>
    private class CallableActionContext(
        Scope scope,
        IReadOnlyList<Value> input, 
        IReadOnlyList<ValueRef> output) : 
        ICallableActionContext
    {
        public IReadOnlyList<Value> Input { set; get; } = input;
        public IReadOnlyList<ValueRef> Output { set; get; } = output;
        public Scope Scope { get; }= scope;
        public CallableInterpreter Interpreter => Scope.Def.Context.f_CallableInterpreter;

        ICallableScope ICallableActionContext.Scope => Scope;
        ICallableInterpreter ICallableActionContext.Interpreter => Interpreter;
    }
}