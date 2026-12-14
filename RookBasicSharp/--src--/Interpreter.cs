using System;
using System.Collections.Generic;
using System.IO;

namespace RookBasicSharp;

/// <summary>Represents a BASIC interpreter</summary>
public class Interpreter
{
    #region nested
    
    public delegate Value BasicFunction(Interpreter interpreter, List<Value> args);

    #endregion

    #region init

    /// <summary>Initializer for <see cref="Interpreter"/></summary>
    /// <param name="input">Input BASIC code</param>
    /// <param name="inStream">Stream for user input</param>
    /// <param name="outStream">Stream for text output</param>
    public Interpreter(string input, TextReader? inStream = null, TextWriter? outStream = null)
    {
        f_InStream = (inStream is null) ? Console.In : inStream;
        f_OutStream = (outStream is null) ? Console.Out : outStream;
        f_Lex = new Lexer(input);
        f_Variables = new(this);
        f_Labels = [];
        f_Loops = [];
        f_Funcs = [];
        f_Ifcounter = 0;
        BuiltIns.InstallAll(this); // map all builtins functions
    }

    #endregion

    #region fields

    private readonly TextReader f_InStream;
    private readonly TextWriter f_OutStream;

    private readonly Lexer f_Lex;
    private Token f_PrevToken; // token before last one
    private Token f_LastToken; // last seen token

    private readonly InterpreterVariableCollection f_Variables;
    private readonly Dictionary<string, Marker> f_Labels; // already seen labels 
    private readonly Dictionary<string, Marker> f_Loops; // for loops

    private readonly Dictionary<string, BasicFunction> f_Funcs; // all maped functions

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
            case TokenType.Assert:
                MM_Cmd_Assert(keyword);
                break;
            case TokenType.Print:
                MM_Cmd_Print(keyword);
                break;
            case TokenType.Input:
                MM_Cmd_Input(keyword);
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

    private void MM_Cmd_Assert(Token keyword)
    {
        bool success = MM_Expr().BinOp(new Value(0), TokenType.Equal).Real != 1;
        if (success) return;
        throw new BasicException("Assertion fault.", keyword.Location);
    }

    private void MM_Cmd_Print(Token keyword)
    {
        bool newline = true;
        while (!f_LastToken.IsEOLOrColon())
        {
            // Is this a semicolon
            if (f_LastToken.Type == TokenType.Semicolon)
            {
                MM_GetNextToken();
                if (f_LastToken.IsEOLOrColon())
                {
                    newline = false;
                    break;
                }
            }
            // No! Is this a comma
            else if (f_LastToken.Type == TokenType.Comma)
            {
                MM_GetNextToken();
                f_OutStream.Write('\t');
            }
            // No!
            else
            {
                f_OutStream.Write(MM_Expr().ToString());
            }
        }
        if (newline)
            f_OutStream.WriteLine();
    }

    private void MM_Cmd_Input(Token keyword)
    {
        while (true)
        {
            MM_Match(TokenType.Identifier);

            f_Variables.Set(f_Lex.Identifier, new Value());

            string? input = f_InStream.ReadLine();
            // try to parse as decimal, if failed read value as string
            if (Value.TryParseReal(input, out Value d))
                f_Variables.Set(f_Lex.Identifier, d);
            else
                f_Variables.Set(f_Lex.Identifier, new Value($"{input}"));

            MM_GetNextToken();
            if (f_LastToken.Type != TokenType.Comma) break;
            MM_GetNextToken();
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
        bool result = (MM_Expr().BinOp(new Value(0), TokenType.Equal).Real == 1);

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

        if (f_Variables.Get(var).BinOp(v, TokenType.More).Real == 1)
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
        f_Variables.Set(var, f_Variables.Get(var).BinOp(new Value(1), TokenType.Plus));
        f_Lex.GoTo(new Marker(
            f_Loops[var].Pointer - 1, 
            new(f_Loops[var].Curr.Line, f_Loops[var].Curr.Column - 1),
            new(f_Loops[var].Curr.Line, f_Loops[var].Curr.Column)));
        f_LastToken = new(TokenType.NewLine, default, "");
    }

    private Value MM_Expr(int min = 0)
    {
        // originally we were using shunting-yard algorithm, but now we parse it recursively 
        Dictionary<TokenType, int> precedens = new Dictionary<TokenType, int>()
            {
                { TokenType.Or, 0 }, { TokenType.And, 0 },
                { TokenType.Equal, 1 }, { TokenType.NotEqual, 1 },
                { TokenType.Less, 1 }, { TokenType.More, 1 },
                { TokenType.LessEqual, 1 },  { TokenType.MoreEqual, 1 },
                { TokenType.Plus, 2 }, { TokenType.Minus, 2 },
                { TokenType.Asterisk, 3 }, {TokenType.Slash, 3 },
                { TokenType.Caret, 4 }
            };

        Value lhs = MM_Primary();

        while (true)
        {
            if (f_LastToken.Type < TokenType.Plus || f_LastToken.Type > TokenType.And || precedens[f_LastToken.Type] < min)
            {
                break;
            }

            TokenType op = f_LastToken.Type;
            int prec = precedens[f_LastToken.Type]; // Operator Precedence
            int assoc = 0; // 0 left, 1 right; Operator associativity
            int nextmin = assoc == 0 ? prec : prec + 1;
            MM_GetNextToken();
            Value rhs = MM_Expr(nextmin);
            lhs = lhs.BinOp(rhs, op);
        }

        return lhs;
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
            // ident | ident '(' args ')'
            if (f_Variables.IsDefined(f_Lex.Identifier))
            {
                prim = f_Variables.Get(f_Lex.Identifier);
            }
            else if (f_Funcs.ContainsKey(f_Lex.Identifier))
            {
                string name = f_Lex.Identifier;
                List<Value> args = new List<Value>();
                MM_GetNextToken();
                MM_Match(TokenType.LParen);

            start:
                if (MM_GetNextToken().Type != TokenType.RParen)
                {
                    args.Add(MM_Expr());
                    if (f_LastToken.Type == TokenType.Comma)
                        goto start;
                }

                prim = f_Funcs[name](null!, args);
            }
            else
            {
                throw new BasicException("Undeclared variable " + f_Lex.Identifier);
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
            TokenType op = f_LastToken.Type;
            MM_GetNextToken();
            prim = MM_Primary().UnaryOp(op);
        }
        else
        {
            throw new BasicException("Unexpected token in primary!", f_LastToken.Location);
        }

        return prim;
    }

    #endregion

    #region methods

    public void AddFunction(string name, BasicFunction function)
    {
        if (!f_Funcs.ContainsKey(name)) f_Funcs.Add(name, function);
        else f_Funcs[name] = function;
    }

    public void Exec()
    {
        f_Exit = false;
        MM_GetNextToken();
        while (!f_Exit) MM_Line(); // do all lines
    }

    #endregion
}