using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

namespace RookBasicSharp;

internal partial class InterpreterContext
{
    /// <remarks>
    ///     Assume
    ///     <br/>- <paramref name="context"/> is not null
    /// </remarks>
    private class ExprEvaluator(InterpreterContext context) : RookBasicSharp.ExprEvaluator
    {
        #region fields

        private readonly InterpreterContext f_Context = context;

        #endregion

        #region RookBasicSharp.ExprEvaluator

        protected override Lexer PP_Lexer => f_Context.f_Lexer;

        protected override Value PP_Identifier(Token identifier)
        {
            var id = f_Context.f_Lexer.Current;
            f_Context.f_Lexer.Next();
            // Is this a function call?
            if (f_Context.f_Stack.Current!.Def.Calls.TryGetValue(id.Location, out var call))
            {
                // Skip left parenthesis
                f_Context.f_Lexer.Next();
                // Gather arguments
                var args = Arguments(TokenType.RParen);
                // Call function
                return f_Context.MM_CallFunction(id, call, args);
            }
            // No!
            if (f_Context.f_Variables.TryGet(id.Operand, out var primVar))
                return primVar.ValueRef.Value;
            throw BasicException.UndeclaredVar(id);
        }

        protected override Value PP_Constant(Token constant)
        {
            var token = f_Context.f_Lexer.Current;
            var name = token.Operand[1..];
            f_Context.f_Lexer.Next();
            if (f_Context.f_Stack.Current!.Def.VisibleConstants.TryGet(name, out var c))
                return c.Value;
            throw new BasicException(
                $"Constant {name} has not yet been defined.", 
                token.Location);
        }

        protected override void PP_EvalPotFuncCall(LineColumnCoord location, CallableHeader header) { }

        #endregion
    }
}