using System;

namespace RookBasicSharp;

internal partial class InterpreterContext
{
    /// <remarks>
    ///     Assume
    ///     <br/>- <paramref name="parse"/> is not null
    /// </remarks>
    private class ConstEvaluator(ParseContext parse) : RookBasicSharp.ExprEvaluator
    {
        private readonly ParseContext f_Parse = parse;

        protected override Lexer PP_Lexer => f_Parse.Lexer;

        protected override Value PP_Identifier(Token identifier)
        {
            var id = f_Parse.Lexer.Current;
            f_Parse.Lexer.Next();
            throw new BasicException("Not implemented yet.");
        }

        protected override Value PP_Constant(Token constant)
        {
            var token = f_Parse.Lexer.Current;
            var name = token.Operand[1..];
            f_Parse.Lexer.Next();
            // Has this constant already been defined?
            if (f_Parse.Stack.Current!.Def1.LocalConsts.TryGetValue(name, out var loc))
            {
                if (loc > token.Location)
                {
                    throw new BasicException(
                        $"Constant {name} has not yet been defined.", 
                        token.Location);
                }
            }
            // Yes!
            return f_Parse.Stack.Current!.VisibleConstants[name].Value;
        }

        protected override void PP_EvalPotFuncCall(LineColumnCoord location, CallableHeader header)
        {
            if (CallableUtil.TryFind(
                f_Parse.Stack.Current!.VisibleCallables, header, out var compatible
                ) && (!compatible.Special))
            {
                // Overwrite whatevers currently there (for example, call added when determining 
                // whether or not a statement was a command or an implicit LET statement)
                f_Parse.Stack.Current!.Calls.Remove(location);
                f_Parse.Stack.Current!.Calls.Add(location, compatible);
            }
        }
    }
}