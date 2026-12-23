using System;
using System.IO;

namespace RookBasicSharp;

internal partial class InterpreterContext
{
    /// <remarks>
    ///     Assume
    ///     <br/>- <paramref name="scope"/> is not null
    /// </remarks>
    private class CallableSpecialContext(Scope scope) : ICallableSpecialContext
    {
        public Scope Scope { get; } = scope;
        public CallableInterpreter Interpreter => Scope.Def.Context.f_CallableInterpreter;
        public Lexer Lexer => Scope.Def.Context.f_Lexer;

        public Variable GetOrCreateVariable(string name)
        {
            ArgumentNullException.ThrowIfNull(name);
            return Scope.Def.Context.MM_GetOrCreateVar(name);
        }

        public Value Expression()
        {
            return Scope.Def.Context.f_ExprEvaluator.Expression();
        }

        public void Match(TokenType type)
        {
            BasicException.Match(Scope.Def.Context.f_Lexer, type);
        }

        ICallableScope ICallableSpecialContext.Scope => Scope;
        ICallableInterpreter ICallableSpecialContext.Interpreter => Interpreter;
    }
}