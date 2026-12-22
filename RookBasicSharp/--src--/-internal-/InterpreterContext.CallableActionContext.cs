using System;
using System.Collections.Generic;
using System.IO;

namespace RookBasicSharp;

internal partial class InterpreterContext
{
    /// <remarks>
    ///     Assume
    ///     <br/>- <paramref name="context"/> is not null
    ///     <br/>- <paramref name="input"/> is not null
    ///     <br/>- <paramref name="output"/> is not null
    /// </remarks>
    private class CallableActionContext(
        InterpreterContext context, 
        IReadOnlyList<Value> input, 
        IReadOnlyList<ValueRef> output) : 
        ICallableActionContext
    {
        private readonly InterpreterContext f_Context = context;
        public TextReader InStream => f_Context.f_Interpreter.InStream;
        public TextWriter OutStream => f_Context.f_Interpreter.OutStream;
        public IROVariableCollection Variables { get; } = context.f_Variables;
        public IROCallableCollection Callables { get; } = context.f_Callables;
        public IReadOnlyList<Value> Input { set; get; } = input;
        public IReadOnlyList<ValueRef> Output { set; get; } = output;
    }
}