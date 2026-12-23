using System;
using System.Collections.Generic;
using System.Collections.Immutable;

namespace RookBasicSharp;

internal abstract class ExprEvaluator
{
    #region const

    public static readonly ImmutableDictionary<TokenType, int> PRECEDENS = 
        new Dictionary<TokenType, int>() {
            { TokenType.Or, 0 }, { TokenType.And, 0 },
            { TokenType.Equal, 1 }, { TokenType.NotEqual, 1 },
            { TokenType.Less, 1 }, { TokenType.More, 1 },
            { TokenType.LessEqual, 1 },  { TokenType.MoreEqual, 1 },
            { TokenType.Plus, 2 }, { TokenType.Minus, 2 },
            { TokenType.Asterisk, 3 }, {TokenType.Slash, 3 },
            { TokenType.Caret, 4 }, 
        }.ToImmutableDictionary();

    #endregion

    #region methods

    public int ParseArguments(TokenType close)
    {
        int argc = 0;
        if (PP_Lexer.Current.Type != close)
        {
            while (true)
            {
                ParseExpression();
                ++argc;
                if (PP_Lexer.Current.Type == TokenType.Comma)
                {
                    PP_Lexer.Next();
                    continue;
                }
                if (PP_Lexer.Current.Type == close)
                    break;
            }
        }
        PP_Lexer.Next();
        return argc;
    }

    public void ParseExpression()
    {
        ParsePrimary();
        while (true)
        {
            Token op = PP_Lexer.Current;
            // Is operator an opening bracket?
            var close = op.Type switch
            {
                TokenType.LParen => TokenType.RParen,
                TokenType.LSqu => TokenType.RSqu,
                _ => TokenType.Unknown,
            };
            if (close != TokenType.Unknown)
            {
                PP_Lexer.Next();
                ParseArguments(close);
            }
            // No!
            else
            {
                // Is operator an actual operator?
                if (!ExprEvaluator.PRECEDENS.TryGetValue(op.Type, out _)) break;
                // Yes! Get right-hand side
                PP_Lexer.Next();
                ParsePrimary();
            }
        }
    }

    public void ParsePrimary()
    {
        // Is this a literal or a constant?
        if (PP_Lexer.Current.Type == TokenType.Value || 
            PP_Lexer.Current.Type == TokenType.Constant)
        {
            PP_Lexer.Next();
        }
        // No! Is this a variable or function call?
        else if (PP_Lexer.Current.Type == TokenType.Identifier)
        {
            var id = PP_Lexer.Current;
            PP_Lexer.Next();
            // Is this a possible function call?
            if (PP_Lexer.Current.Type == TokenType.LParen)
            {
                PP_Lexer.Next();
                var argc = ParseArguments(TokenType.RParen);
                var header = CallableHeader.CreateRegular(id.Operand, argc, 1);
                PP_EvalPotFuncCall(id.Location, header);
            }
        }
        // No! Is this a parenthesis block?
        else if (PP_Lexer.Current.Type == TokenType.LParen)
        {
            PP_Lexer.Next();
            ParseExpression();
            BasicException.Match(PP_Lexer, TokenType.RParen);
            PP_Lexer.Next();
        }
        // No! Is this a unary operator?
        else if (PP_Lexer.Current.Type == TokenType.Plus || 
            PP_Lexer.Current.Type == TokenType.Minus || 
            PP_Lexer.Current.Type == TokenType.Not)
        {
            PP_Lexer.Next();
            ParsePrimary();
        }
        // No!
        else
        {
            throw BasicException.Unexpected(PP_Lexer.Current);
        }
    }

    public List<Value> Arguments(TokenType close)
    {
        if (PP_Lexer.Current.Type != close)
        {
            List<Value> args = [];
            while (true)
            {
                args.Add(Expression());
                if (PP_Lexer.Current.Type == close)
                    break;
                if (PP_Lexer.Current.Type == TokenType.Comma)
                    PP_Lexer.Next();
            }
            PP_Lexer.Next();
            return args;
        }
        PP_Lexer.Next();
        return [];
    }

    public Value Expression()
    {
        // Gather operations
        Value value = Primary();
        List<(Value value, Token op)> oppairs = [];
        int maxPrec = 0;
        while (true)
        {
            Token op = PP_Lexer.Current;
            // Is this an indexer?
            var close = op.Type switch
            {
                TokenType.LParen => TokenType.RParen,
                TokenType.LSqu => TokenType.RSqu,
                _ => TokenType.Unknown,
            };
            if (close != TokenType.Unknown)
            {
                PP_Lexer.Next();
                // Gather indexes
                var args = Arguments(close);
                // Perform index operation
                try
                { value = value.GetIndex(args); }
                catch (BasicException e) when (e.Line <= 0)
                { throw new BasicException(e.BaseMessage, op.Location); }
                // Next
                continue;
            }
            // No!
            oppairs.Add((value, op));
            // Is operator an actual operator?
            if (!PRECEDENS.TryGetValue(op.Type, out var prec)) break;
            if (maxPrec < prec) maxPrec = prec;
            // Yes! Get right-hand side
            PP_Lexer.Next();
            value = Primary();
        }
        // Solve
        while (maxPrec >= 0)
        {
            int i = 1;
            while (i < oppairs.Count)
            {
                var prev = oppairs[i - 1];
                var curr = oppairs[i];
                if (PRECEDENS[prev.op.Type] == maxPrec)
                {
                    value = BasicException.Call(prev.op, () => prev.value.BinOp(curr.value, prev.op.Type));
                    oppairs[i] = (value, curr.op);
                    oppairs.RemoveAt(i - 1);
                }
                else
                {
                    ++i;
                }
            }
            --maxPrec;
        }
        // Success!!!
        return oppairs[0].value;
    }

    public Value Primary()
    {
        Value prim;
        if (PP_Lexer.Current.Type == TokenType.Value)
        {
            prim = PP_Lexer.Current.Value;
            PP_Lexer.Next();
        }
        else if (PP_Lexer.Current.Type == TokenType.Constant)
        {
            prim = PP_Constant(PP_Lexer.Current);
        }
        else if (PP_Lexer.Current.Type == TokenType.Identifier)
        {
            prim = PP_Identifier(PP_Lexer.Current);
        }
        else if (PP_Lexer.Current.Type == TokenType.LParen)
        {
            // '(' expr ')'
            PP_Lexer.Next();
            prim = Expression();
            BasicException.Match(PP_Lexer, TokenType.RParen);
            PP_Lexer.Next();
        }
        else if (PP_Lexer.Current.Type == TokenType.Plus || 
            PP_Lexer.Current.Type == TokenType.Minus || 
            PP_Lexer.Current.Type == TokenType.Not)
        {
            // unary operator
            // '-' | '+' primary
            var op = PP_Lexer.Current.Type;
            var location = PP_Lexer.Current.Location;
            PP_Lexer.Next();
            // Perform operation
            try
            { prim = Primary().UnaryOp(op); }
            catch (BasicException e) when (e.Line <= 0)
            { throw new BasicException(e.BaseMessage, location); }
        }
        else
        {
            throw BasicException.Unexpected(PP_Lexer.Current);
        }
        return prim;
    }

    #endregion

    #region abstract
    
    protected abstract Lexer PP_Lexer { get; }

    /// <remarks>
    ///     Assume
    ///     <br/>- <paramref name="identifier"/>.Type == <see cref="TokenType.Identifier"/>
    /// </remarks>
    protected abstract Value PP_Identifier(Token identifier);

    /// <remarks>
    ///     Assume
    ///     <br/>- <paramref name="constant"/>.Type == <see cref="TokenType.Constant"/>
    /// </remarks>
    protected abstract Value PP_Constant(Token constant);

    protected abstract void PP_EvalPotFuncCall(LineColumnCoord location, CallableHeader header);

    #endregion
}