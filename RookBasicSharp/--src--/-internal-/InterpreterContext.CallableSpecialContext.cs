using System;
using System.IO;

namespace RookBasicSharp;

internal partial class InterpreterContext
{
    /// <remarks>
    ///     Assume
    ///     <br/>- <paramref name="context"/> is not null
    /// </remarks>
    private class CallableSpecialContext(InterpreterContext context) : ICallableSpecialContext
    {
        private readonly InterpreterContext f_Context = context;
        public TextReader InStream => f_Context.f_Interpreter.InStream;
        public TextWriter OutStream => f_Context.f_Interpreter.OutStream;
        public Lexer Lexer => f_Context.f_Lexer;
        public IReadOnlyVariableContext Variables { get; } = context.f_Variables;
        public IReadOnlyCallableContext Callables { get; } = context.f_Callables;

        public Variable GetOrCreateVariable(string name)
        {
            ArgumentNullException.ThrowIfNull(name);
            return f_Context.MM_GetOrCreateVar(name);
        }

        public Value Expression()
        {
            return f_Context.MM_ExecExpression();
        }

        public void Match(TokenType type)
        {
            MM_Match(f_Context.f_Lexer, type);
        }
    }
}