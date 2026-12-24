using System;
using System.IO;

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
            // Make sure this is a parenthesis
            if (f_Parse.Lexer.Current.Type != TokenType.LParen)
            {
                throw new BasicException(
                    "Variables cannot be used for defining constants.",
                    id.Location);
            }
            f_Parse.Lexer.Next();
            // Get arguments
            var args = Arguments(TokenType.RParen);
            // Find function
            var scope = f_Parse.Stack.Current!;
            var header = CallableHeader.CreateRegular(id.Operand, args.Count, 1);
            if (CallableUtil.TryFindFunc(scope.VisibleCallables, header, out var compatible))
            {
                // Make sure this is a global function
                if (!scope.VisibleCallables[compatible])
                {
                    throw new BasicException(
                        "User-defined functions cannot be used for defining constants.",
                        id.Location);
                }
                // Call function
                CallableConstContext context = new(args);
                f_Parse.GlobalCallables[compatible].Run(context);
                return context.Output[0].Value;
            }
            // This is invalid
            foreach ((var callable, var isGlobal) in scope.VisibleCallables)
            {
                if (callable.Name != id.Operand || (!isGlobal)) continue;
                throw new BasicException($"Invalid syntax for {id.Operand.UpCase()}.", id.Location);
            }
            throw new BasicException($"Unknown function: {id.Operand.UpCase()}.", id.Location);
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
            var scope = f_Parse.Stack.Current!;
            if (CallableUtil.TryFindFunc(scope.VisibleCallables, header, out var compatible))
            {
                // Overwrite whatevers currently there (for example, call added when determining 
                // whether or not a statement was a command or an implicit LET statement)
                scope.Calls.Remove(location);
                scope.Calls.Add(location, compatible);
            }
        }
    }
}