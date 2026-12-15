using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;

namespace RookBasicSharp;

/// <summary>Represents a BASIC interpreter</summary>
public class Interpreter
{
    #region nested

    /// <remarks>
    ///     Assume
    ///     <br/>- <paramref name="interpreter"/> is not null
    /// </remarks>
    private class CommandContext(Interpreter interpreter) : IInterpreterCommandContext
    {
        private readonly Interpreter f_Interpreter = interpreter;

        public TextReader InStream => f_Interpreter.f_InStream;
        public TextWriter OutStream => f_Interpreter.f_OutStream;
        public InterpreterVariableCollection Variables => f_Interpreter.f_Variables;
        public InterpreterCommandCollection Commands => f_Interpreter.f_Commands;
        public Token LastToken => f_Interpreter.f_LastToken;
        public Token PrevToken => f_Interpreter.f_PrevToken;
        public Token Keyword { get; set; }

        public void Match(TokenType type) => f_Interpreter.MM_Match(type);
        public Token GetNextToken() => f_Interpreter.MM_GetNextToken();
        public Value Expression() => f_Interpreter.MM_Expr();
    }

    /// <remarks>
    ///     Assume
    ///     <br/>- <paramref name="interpreter"/> is not null
    /// </remarks>
    private class FunctionContext(Interpreter interpreter) : IInterpreterFunctionContext
    {
        private readonly Interpreter f_Interpreter = interpreter;

        public TextReader InStream => f_Interpreter.f_InStream;
        public TextWriter OutStream => f_Interpreter.f_OutStream;
        public InterpreterVariableCollection Variables => f_Interpreter.f_Variables;
        public InterpreterCommandCollection Commands => f_Interpreter.f_Commands;
        public IReadOnlyList<Value> Arguments { get; set; } = [];
    }

    #endregion

    #region init

    /// <summary>Initializer for <see cref="Interpreter"/></summary>
    /// <param name="input">Input BASIC code</param>
    /// <param name="inStream">Stream for user input</param>
    /// <param name="outStream">Stream for text output</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="input"/> is null
    /// </exception>
    public Interpreter(string input, TextReader? inStream = null, TextWriter? outStream = null)
    {
        try
        {
            f_CommandContext = new(this);
            f_FunctionContext = new(this);
            f_InStream = (inStream is null) ? Console.In : inStream;
            f_OutStream = (outStream is null) ? Console.Out : outStream;
            f_Lex = new Lexer(this, input);
            f_Variables = new(this);
            f_Labels = [];
            f_Loops = [];
            f_Commands = new(this)
            {
                { "ASSERT", BuiltInCommands.Assert },
                { "PRINT", BuiltInCommands.Print },
                { "INPUT", BuiltInCommands.Input },
            };
            f_Functions = new(this)
            {
                { "STR", BuiltInFunctions.Str },
                { "NUM", BuiltInFunctions.Num },
                { "ISSTR", BuiltInFunctions.IsStr },
                { "ISNUM", BuiltInFunctions.IsNum },
                { "ABS", BuiltInFunctions.Abs },
                { "MIN", BuiltInFunctions.Min },
                { "MAX", BuiltInFunctions.Max },
                { "NOT", BuiltInFunctions.Not },
            };
            f_Ifcounter = 0;
        }
        catch when (input is null)
        { throw new ArgumentNullException(nameof(input)); }
    }

    #endregion

    #region const

    private static readonly ImmutableDictionary<TokenType, int> PRECEDENS = 
        new Dictionary<TokenType, int>() {
            { TokenType.Or, 0 }, { TokenType.And, 0 },
            { TokenType.Equal, 1 }, { TokenType.NotEqual, 1 },
            { TokenType.Less, 1 }, { TokenType.More, 1 },
            { TokenType.LessEqual, 1 },  { TokenType.MoreEqual, 1 },
            { TokenType.Plus, 2 }, { TokenType.Minus, 2 },
            { TokenType.Asterisk, 3 }, {TokenType.Slash, 3 },
            { TokenType.Caret, 4 }
        }.ToImmutableDictionary();

    #endregion

    #region fields

    private readonly CommandContext f_CommandContext;
    private readonly FunctionContext f_FunctionContext;

    private readonly TextReader f_InStream;
    private readonly TextWriter f_OutStream;

    private readonly Lexer f_Lex;
    private Token f_PrevToken; // token before last one
    private Token f_LastToken; // last seen token

    private readonly InterpreterVariableCollection f_Variables;
    private readonly Dictionary<string, Marker> f_Labels; // already seen labels 
    private readonly Dictionary<string, Marker> f_Loops; // for loops

    private readonly InterpreterCommandCollection f_Commands;
    private readonly InterpreterFunctionCollection f_Functions;

    private int f_Ifcounter; // counter used for matching "if" with "else"

    private Marker f_LineMarker; // current line marker

    private bool f_Exit; // do we need to exit?

    #endregion

    #region properties

    /// <summary>Stream for user input</summary>
    public TextReader InStream => f_InStream;

    /// <summary>Stream for text output</summary>
    public TextWriter OutStream => f_OutStream;

    /// <summary>Defined variables</summary>
    public InterpreterVariableCollection Variables => f_Variables;

    /// <summary>Commands</summary>
    public InterpreterCommandCollection Commands => f_Commands;

    /// <summary>Functions</summary>
    public InterpreterFunctionCollection Functions => f_Functions;

    #endregion

    #region private methods

    private void MM_Match(TokenType tok)
    {
        // check if current token is what we expect it to be
        if (f_LastToken.Type == tok) return;
        throw new BasicException($"Expected {tok} got {f_LastToken}.", f_LastToken.Location);
    }

    private Token MM_GetNextToken()
    {
        f_PrevToken = f_LastToken;
        f_LastToken = f_Lex.GetToken();

        if (f_LastToken.IsEOF() && f_PrevToken.IsEOF())
            throw new BasicException("Unexpected end of file.", f_LastToken.Location);

        return f_LastToken;
    }

    private Value MM_Expr(int min = -1)
    {
        // Gather operations
        Value value = MM_Primary();
        List<(Value value, Token op)> oppairs = [];
        int maxPrec = 0;
        while (true)
        {
            Token op = f_LastToken;
            oppairs.Add((value, op));
            // Is operator an actual operator?
            if (!PRECEDENS.TryGetValue(op.Type, out var prec)) break;
            if (maxPrec < prec) maxPrec = prec;
            // Yes! Get right-hand side
            MM_GetNextToken();
            value = MM_Primary();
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
                    try
                    { value = prev.value.BinOp(curr.value, prev.op.Type); }
                    catch (BasicException e) when (e.Line <= 0)
                    { throw new BasicException(e.BaseMessage, prev.op.Location); }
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

    private Value MM_Primary()
    {
        Value prim = Value.Zero;

        if (f_LastToken.Type == TokenType.Value)
        {
            // number | string
            prim = f_Lex.Value;
            MM_GetNextToken();
        }
        else if (f_LastToken.Type == TokenType.Identifier)
        {
            // Is this a variable?
            if (!f_Variables.TryGet(f_LastToken.Operand, out prim))
            {
                // No! Is it a function?
                if (f_Functions.TryGet(f_LastToken.Operand, out var func))
                {
                    var name = f_LastToken.Operand;
                    var location = f_LastToken.Location;
                    List<Value> args = [];
                    MM_GetNextToken();
                    MM_Match(TokenType.LParen);

                start:
                    if (MM_GetNextToken().Type != TokenType.RParen)
                    {
                        args.Add(MM_Expr());
                        if (f_LastToken.Type == TokenType.Comma)
                            goto start;
                    }

                    f_FunctionContext.Arguments = args;
                    try
                    {  prim = func(f_FunctionContext); }
                    catch (BasicException e) when (e.Line <= 0)
                    { throw new BasicException(e.BaseMessage, location); }
                }
                // No!
                else
                {
                    throw new BasicException("Undeclared variable " + f_Lex.Identifier);
                }
            }
            MM_GetNextToken();
        }
        else if (f_LastToken.Type == TokenType.LParen)
        {
            // '(' expr ')'
            MM_GetNextToken();
            prim = MM_Expr();
            MM_Match(TokenType.RParen);
            MM_GetNextToken();
        }
        else if (f_LastToken.Type == TokenType.Plus || f_LastToken.Type == TokenType.Minus || f_LastToken.Type == TokenType.Not)
        {
            // unary operator
            // '-' | '+' primary
            var op = f_LastToken.Type;
            var location = f_LastToken.Location;
            MM_GetNextToken();
            // Perform operation
            try
            { prim = MM_Primary().UnaryOp(op); }
            catch (BasicException e) when (e.Line <= 0)
            { throw new BasicException(e.BaseMessage, location); }
        }
        else
        {
            throw new BasicException("Unexpected token in primary!", f_LastToken.Location);
        }

        return prim;
    }

    private void MM_Line()
    {
        // skip empty new lines
        while (f_LastToken.Type == TokenType.NewLine) MM_GetNextToken();

        if (f_LastToken.IsEOF())
        {
            f_Exit = true;
            return;
        }

        f_LineMarker = f_Lex.TokenMarker; // save current line marker
        MM_Statment(); // evaluate statment

        if (f_LastToken.IsEOL()) return;
        throw new BasicException($"Expected new line got {f_LastToken}.", f_LastToken.Location);
    }

    private void MM_Statment()
    {
        Token keyword = f_LastToken;
        MM_GetNextToken();
        switch (keyword.Type)
        {
            case TokenType.Command:
                f_CommandContext.Keyword = keyword;
                f_Commands[keyword.Operand](f_CommandContext);
                break;
            case TokenType.Goto:
                MM_St_Goto(keyword);
                break;
            case TokenType.If:
                MM_St_If(keyword);
                break;
            case TokenType.Else:
                MM_St_Else(keyword);
                break;
            case TokenType.EndIf:
                break;
            case TokenType.For:
                MM_St_For(keyword);
                break;
            case TokenType.Next:
                MM_St_Next(keyword);
                break;
            case TokenType.Let:
                MM_St_Let(keyword);
                break;
            case TokenType.End:
                MM_St_End(keyword);
                break;
            case TokenType.Identifier:
                if (f_LastToken.Type == TokenType.Equal)
                    MM_St_Let(keyword);
                else if (f_LastToken.Type == TokenType.Colon)
                    MM_St_Label(keyword);
                else goto default;
                break;
            case TokenType.EOF:
                f_Exit = true;
                break;
            default:
                throw new BasicException($"Expect keyword got {keyword.Type}", keyword.Location);
        }
        if (f_LastToken.Type == TokenType.Colon)
        {
            // we can execute more statments in single line if we use ":"
            MM_GetNextToken();
            MM_Statment();
        }
    }

    private void MM_St_Goto(Token keyword)
    {
        MM_Match(TokenType.Identifier);
        var name = f_Lex.Identifier;
        var token = f_LastToken;

        if (!f_Labels.ContainsKey(name))
        {
            // if we didn't encaunter required label yet, start to search for it
            while (true)
            {
                if (MM_GetNextToken().Type == TokenType.Colon && f_PrevToken.Type == TokenType.Identifier)
                {
                    if (!f_Labels.ContainsKey(f_Lex.Identifier))
                        f_Labels.Add(f_Lex.Identifier, f_Lex.TokenMarker);
                    if (f_Lex.Identifier == name)
                        break;
                }
                if (f_LastToken.IsEOF())
                    throw new BasicException($"Cannot find label named {name}.", token.Location);
            }
        }
        f_Lex.GoTo(f_Labels[name]);
        f_LastToken = new(TokenType.NewLine, default, "");
    }

    private void MM_St_If(Token keyword)
    {
        // check if argument is equal to 0
        bool result = (bool)MM_Expr().BinOp(new Value(0), TokenType.Equal);

        MM_Match(TokenType.Then);
        MM_GetNextToken();

        if (result)
        {
            // in case "if" evaulate to zero skip to matching else or endif
            int i = f_Ifcounter;
            while (true)
            {
                if (f_LastToken.Type == TokenType.If)
                {
                    i++;
                }
                else if (f_LastToken.Type == TokenType.Else)
                {
                    if (i == f_Ifcounter)
                    {
                        MM_GetNextToken();
                        return;
                    }
                }
                else if (f_LastToken.Type == TokenType.EndIf)
                {
                    if (i == f_Ifcounter)
                    {
                        MM_GetNextToken();
                        return;
                    }
                    i--;
                }
                MM_GetNextToken();
            }
        }
    }

    private void MM_St_Else(Token keyword)
    {
        // skip to matching endif
        int i = f_Ifcounter;
        while (true)
        {
            if (f_LastToken.Type == TokenType.If)
            {
                i++;
            }
            else if (f_LastToken.Type == TokenType.EndIf)
            {
                if (i == f_Ifcounter)
                {
                    MM_GetNextToken();
                    return;
                }
                i--;
            }
            MM_GetNextToken();
        }
    }

    private void MM_St_Label(Token keyword)
    {
        string name = f_Lex.Identifier;
        if (!f_Labels.ContainsKey(name)) f_Labels.Add(name, f_Lex.TokenMarker);

        MM_GetNextToken();
        MM_Match(TokenType.NewLine);
    }

    private void MM_St_End(Token keyword)
    {
        f_Exit = true;
    }

    private void MM_St_Let(Token keyword)
    {
        if (f_LastToken.Type != TokenType.Equal)
        {
            MM_Match(TokenType.Identifier);
            MM_GetNextToken();
            MM_Match(TokenType.Equal);
        }

        string id = f_Lex.Identifier;

        MM_GetNextToken();

        f_Variables.Set(id, MM_Expr());
    }

    private void MM_St_For(Token keyword)
    {
        MM_Match(TokenType.Identifier);
        string var = f_Lex.Identifier;

        MM_GetNextToken();
        MM_Match(TokenType.Equal);

        MM_GetNextToken();
        Value v = MM_Expr();

        // save for loop marker
        if (f_Loops.ContainsKey(var))
        {
            f_Loops[var] = f_LineMarker;
        }
        else
        {
            f_Variables.Set(var, v);
            f_Loops.Add(var, f_LineMarker);
        }

        MM_Match(TokenType.To);

        MM_GetNextToken();
        v = MM_Expr();

        if ((bool)f_Variables[var].BinOp(v, TokenType.More))
        {
            while (true)
            {
                while (!(MM_GetNextToken().Type == TokenType.Identifier && f_PrevToken.Type == TokenType.Next)) ;
                if (f_Lex.Identifier == var)
                {
                    f_Loops.Remove(var);
                    MM_GetNextToken();
                    MM_Match(TokenType.NewLine);
                    break;
                }
            }
        }
    }

    private void MM_St_Next(Token keyword)
    {
        // jump to begining of the "for" loop
        MM_Match(TokenType.Identifier);
        string var = f_Lex.Identifier;
        f_Variables.Set(var, f_Variables[var].BinOp(new Value(1), TokenType.Plus));
        f_Lex.GoTo(new Marker(
            f_Loops[var].Pointer - 1, 
            new(f_Loops[var].Curr.Line, f_Loops[var].Curr.Column - 1),
            new(f_Loops[var].Curr.Line, f_Loops[var].Curr.Column)));
        f_LastToken = new(TokenType.NewLine, default, "");
    }

    #endregion

    #region methods

    public void Exec()
    {
        f_Exit = false;
        MM_GetNextToken();
        while (!f_Exit) MM_Line(); // do all lines
    }

    #endregion
}