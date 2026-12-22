using System;
using System.Collections.Generic;
using System.IO;

namespace RookBasicSharp;

internal partial class InterpreterContext
{
    /// <remarks>
    ///     Assume
    ///     <br/>- <paramref name="context"/> is not null
    /// </remarks>
    private class CallableInterpreter(InterpreterContext context) : 
        ICallableInterpreter
    {
        private readonly InterpreterContext f_Context = context;
        public TextReader InStream => f_Context.f_Interpreter.InStream;
        public TextWriter OutStream => f_Context.f_Interpreter.OutStream;
    }
}