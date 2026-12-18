using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Linq;

namespace RookBasicSharp;

internal class InterpreterContext
{
    #region nested

    private class PreInterpretContext
    {
        /// <remarks>
        ///     Assume
        ///     <br/>- <paramref name="interpreter"/> is not null
        ///     <br/>- <paramref name="lexer"/> is not null
        /// </remarks>
        public PreInterpretContext(Interpreter interpreter, Lexer lexer)
        {
            SkipContext = new(this);
            Interpreter = interpreter;
            Lexer = lexer;
            Ifs = [];
            Fors = [];
            Labels = [];
            IfStack = [];
            ForStack = [];
        }

        public CommandSkipContext SkipContext { get; }
        public Interpreter Interpreter { get; }
        public Lexer Lexer { get; }
        public Dictionary<Token, LineColumnCoord> Ifs { get; }
        public Dictionary<Token, LineColumnCoord> Fors { get; }
        public Dictionary<string, LineColumnCoord> Labels { get; }
        public List<Token> IfStack { get; }
        public List<Token> ForStack { get; }
    }

    /// <remarks>
    ///     Assume
    ///     <br/>- <paramref name="context"/> is not null
    ///     <br/>- <paramref name="skipExpression"/> is not null
    /// </remarks>
    private class CommandContext(InterpreterContext context) : 
        IInterpreterCommandContext
    {
        private readonly InterpreterContext f_Context = context;

        public TextReader InStream => f_Context.f_Interpreter.InStream;
        public TextWriter OutStream => f_Context.f_Interpreter.OutStream;
        public InterpreterVariableCollection Variables => f_Context.f_Interpreter.Variables;
        public InterpreterCommandCollection Commands => f_Context.f_Interpreter.Commands;
        public Lexer Lexer => f_Context.f_Lexer;
        public Token Keyword { get; set; }
        public void Match(TokenType type) => f_Context.MM_Match(type);
        public Value Expression() => f_Context.MM_Expression();
        public IReadOnlyList<Value> GetArguments() => f_Context.MM_CmdArguments();
    }

    /// <remarks>
    ///     Assume
    ///     <br/>- <paramref name="preContext"/> is not null
    /// </remarks>
    private class CommandSkipContext(PreInterpretContext preContext) : 
        IInterpreterCommandSkipContext
    {
        private readonly PreInterpretContext f_PreContext = preContext;

        public Lexer Lexer => f_PreContext.Lexer;
        public Token Keyword { get; set; }
        public void Match(TokenType type) => MM_PreMatch(f_PreContext, type);
        public void SkipExpression() => MM_PreExpression(f_PreContext);
        public void SkipArguments() => MM_CmdPreArguments(f_PreContext);
    }

    /// <remarks>
    ///     Assume
    ///     <br/>- <paramref name="context"/> is not null
    /// </remarks>
    private class FunctionContext(InterpreterContext context) : IInterpreterFunctionContext
    {
        private readonly InterpreterContext f_Context = context;

        public TextReader InStream => f_Context.f_Interpreter.InStream;
        public TextWriter OutStream => f_Context.f_Interpreter.OutStream;
        public InterpreterVariableCollection Variables => f_Context.f_Interpreter.Variables;
        public InterpreterCommandCollection Commands => f_Context.f_Interpreter.Commands;
        public IReadOnlyList<Value> Arguments { get; set; } = [];
    }

    private readonly struct ForStackItem(string varName, Value to, Value step, 
        LineColumnCoord blockBeg, LineColumnCoord blockEnd)
    {
        public string VarName { get; } = varName;
        public Value To { get; } = to;
        public Value Step { get; } = step;
        public LineColumnCoord BlockBeg { get; } = blockBeg;
        public LineColumnCoord BlockEnd { get; } = blockEnd;
    }

    #endregion

    #region init

    /// <remarks>
    ///     Assume
    ///     <br/>- <paramref name="interpreter"/> is not null
    /// </remarks>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="input"/> is null
    /// </exception>
    public InterpreterContext(Interpreter interpreter, string input)
    {
        try
        {
            f_CommandContext = new(this);
            f_FunctionContext = new(this);
            f_Interpreter = interpreter;
            f_Lexer = new(input);
            MM_PreInterpret(f_Interpreter, f_Lexer, out f_Ifs, out f_Fors, out f_Labels);
            f_SubStack = [];
            f_ForStack = [];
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
            { TokenType.Caret, 4 }, 
        }.ToImmutableDictionary();

    #endregion

    #region fields

    private readonly CommandContext f_CommandContext;
    private readonly FunctionContext f_FunctionContext;
    private readonly Interpreter f_Interpreter;
    private readonly Lexer f_Lexer;
    private readonly IReadOnlyDictionary<Token, LineColumnCoord> f_Ifs;
    private readonly IReadOnlyDictionary<Token, LineColumnCoord> f_Fors;
    private readonly IReadOnlyDictionary<string, LineColumnCoord> f_Labels;

    private readonly List<LineColumnCoord> f_SubStack;
    private readonly List<ForStackItem> f_ForStack;

    #endregion

    #region private methods

    private static BasicException MM_Err_Unexpected(Token token)
    {
        return new BasicException($"Unexpected {token.Type}.", token.Location);
    }

    private static BasicException MM_Err_NumOverflow(Token token)
    {
        return new BasicException("Numeric overflow.", token.Location);
    }

    private static BasicException MM_Err_ExpectedNumber(Token token)
    {
        return new BasicException("Expected a number.", token.Location);
    }

    private static BasicException MM_Err_UndeclaredVar(Token token)
    {
        return new($"Undeclared variable: {token.Operand}", token.Location);
    }

    private static BasicException MM_Err_WrongValueType(Token token, ValueType expected, ValueType got)
    {
        return new($"Expected a {expected} type; got {got}.", token.Location);
    }

    /// <remarks>
    ///     Assume
    ///     <br/>- <paramref name="action"/> is not null
    /// </remarks>
    private static void MM_Run(Token token, Action action)
    {
        try
        { action(); }
        catch (BasicException e) when (e.Line <= 0)
        { throw new BasicException(e.BaseMessage, token.Location); }
    }

    /// <remarks>
    ///     Assume
    ///     <br/>- <paramref name="func"/> is not null
    /// </remarks>
    private static T MM_Call<T>(Token token, Func<T> func)
    {
        try
        { return func(); }
        catch (BasicException e) when (e.Line <= 0)
        { throw new BasicException(e.BaseMessage, token.Location); }
    }

    /// <remarks>
    ///     Assume
    ///     <br/>- <paramref name="interpreter"/> is not null
    ///     <br/>- <paramref name="lexer"/> is not null
    /// </remarks>
    private static void MM_PreInterpret(Interpreter interpreter, Lexer lexer,
        out IReadOnlyDictionary<Token, LineColumnCoord> ifs,
        out IReadOnlyDictionary<Token, LineColumnCoord> fors,
        out IReadOnlyDictionary<string, LineColumnCoord> labels)
    {
        PreInterpretContext context = new(interpreter, lexer);
        // Go thru code
        lexer.Goto(0);
        while ((lexer.CurrentIndex + 1) < lexer.Count)
        {
            Token keyword = lexer.Current;
            // Is this empty?
            if (keyword.Type == TokenType.NewLine || keyword.Type == TokenType.Colon)
            {
                lexer.TryNext();
                continue;
            }
            // No! Evaluate current statement.
            lexer.Next();
            switch (keyword.Type)
            {
                case TokenType.Let:
                    MM_Pre_Let(context);
                    break;
                case TokenType.Dim:
                    MM_Pre_Dim(context);
                    break;
                case TokenType.End:
                    break;
                case TokenType.Goto:
                    MM_Pre_Goto(context);
                    break;
                case TokenType.Gosub:
                    MM_Pre_Gosub(context);
                    break;
                case TokenType.Return:
                    MM_Pre_Return(context);
                    break;
                case TokenType.If:
                    MM_Pre_If(context);
                    break;
                case TokenType.Else:
                    MM_Pre_Else(context);
                    break;
                case TokenType.ElseIf:
                    MM_Pre_ElseIf(context);
                    break;
                case TokenType.EndIf:
                    MM_Pre_EndIf(context);
                    break;
                case TokenType.For:
                    MM_Pre_For(context);
                    break;
                case TokenType.Next:
                    MM_Pre_Next(context);
                    break;
                case TokenType.Continue:
                    MM_Pre_Continue(context);
                    break;
                case TokenType.Break:
                    MM_Pre_Break(context);
                    break;
                case TokenType.Identifier:
                    if (lexer.Current.Type == TokenType.Colon)
                    {
                        MM_Pre_Label(context);
                    }
                    else if (interpreter.Commands.Exists(keyword.Operand))
                    {
                        MM_Pre_Command(context);
                    }
                    else
                    {
                        lexer.Prev();
                        MM_Pre_Let(context);
                    }
                    break;
                default:
                    throw new BasicException(
                        $"Expect keyword; got {keyword.Type}", 
                        keyword.Location);
            }
        }
        // Make sure if-stack is empty
        if (context.IfStack.Count > 0)
        {
            var token = context.IfStack[^1];
            throw new BasicException(
                $"{token.Type} without {TokenType.EndIf}.", 
                token.Location);
        }
        // Success!!!
        ifs = context.Ifs;
        fors = context.Fors;
        labels = context.Labels;
    }

    private void MM_Execute()
    {
        // Execute till there's nothing left
        f_Lexer.Goto(0);
        while ((f_Lexer.CurrentIndex + 1) < f_Lexer.Count)
            MM_Statement();
    }

    private void MM_Statement()
    {
        // Skip if empty
        if (f_Lexer.Current.Type == TokenType.NewLine || f_Lexer.Current.Type == TokenType.Colon)
        {
            f_Lexer.TryNext();
            return;
        }
        // Evaluate current statement
        Token keyword = f_Lexer.Current;
        f_Lexer.Next();
        switch (keyword.Type)
        {
            case TokenType.Let:
                MM_St_Let();
                break;
            case TokenType.Dim:
                MM_St_Dim();
                break;
            case TokenType.End:
                f_Lexer.Goto(f_Lexer.Count - 1);
                break;
            case TokenType.Goto:
                MM_St_Goto();
                break;
            case TokenType.Gosub:
                MM_St_Gosub();
                break;
            case TokenType.Return:
                MM_St_Return();
                break;
            case TokenType.If:
                MM_St_If();
                break;
            case TokenType.Else:
                MM_St_Else();
                break;
            case TokenType.ElseIf:
                MM_St_ElseIf();
                break;
            case TokenType.EndIf:
                MM_St_EndIf();
                break;
            case TokenType.For:
                MM_St_For();
                break;
            case TokenType.Next:
                MM_St_Next();
                break;
            case TokenType.Continue:
                MM_St_Continue();
                break;
            case TokenType.Break:
                MM_St_Break();
                break;
            case TokenType.Identifier:
                if (f_Lexer.Current.Type == TokenType.Colon)
                {
                    MM_St_Label();
                }
                else if (f_Interpreter.Commands.Exists(keyword.Operand))
                {
                    MM_St_Command();
                }
                else
                {
                    f_Lexer.Prev();
                    MM_St_Let();
                }
                break;
            default:
                throw new BasicException(
                    $"Expect keyword; got {keyword.Type}", 
                    keyword.Location);
        }
    }

    private static bool MM_EvaluateFor(Value value, Value to, Value step)
    {
        if ((bool)step.BinOp(Value.Zero, TokenType.More))
            return (bool)value.BinOp(to, TokenType.LessEqual);
        return (bool)value.BinOp(to, TokenType.MoreEqual);
    }

    #endregion

    #region Match, Expression, Primary, Arguments

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_PreMatch(PreInterpretContext context, TokenType type)
    {
        // check if current token is what we expect it to be
        if (context.Lexer.Current.Type == type) return;
        throw new BasicException(
            $"Expected {type}; got {context.Lexer.Current.Type}.", 
            context.Lexer.Current.Location);
    }

    private void MM_Match(TokenType type)
    {
        // check if current token is what we expect it to be
        if (f_Lexer.Current.Type == type) return;
        throw new BasicException(
            $"Expected {type}; got {f_Lexer.Current.Type}.", 
            f_Lexer.Current.Location);
    }

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_PreExpression(PreInterpretContext context)
    {
        MM_PrePrimary(context);
        while (true)
        {
            Token op = context.Lexer.Current;
            // Is operator an opening bracket?
            var close = op.Type switch
            {
                TokenType.LParen => TokenType.RParen,
                TokenType.LSqu => TokenType.RSqu,
                _ => TokenType.Unknown,
            };
            if (close != TokenType.Unknown)
            {
                context.Lexer.Next();
                MM_PreArguments(context, close);
            }
            // No!
            else
            {
                // Is operator an actual operator?
                if (!PRECEDENS.TryGetValue(op.Type, out _)) break;
                // Yes! Get right-hand side
                context.Lexer.Next();
                MM_PrePrimary(context);
            }
        }
    }

    private Value MM_Expression()
    {
        // Gather operations
        Value value = MM_Primary();
        List<(Value value, Token op)> oppairs = [];
        int maxPrec = 0;
        while (true)
        {
            Token op = f_Lexer.Current;
            // Is this an indexer?
            var close = op.Type switch
            {
                TokenType.LParen => TokenType.RParen,
                TokenType.LSqu => TokenType.RSqu,
                _ => TokenType.Unknown,
            };
            if (close != TokenType.Unknown)
            {
                f_Lexer.Next();
                // Gather indexes
                var args = MM_Arguments(close);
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
            f_Lexer.Next();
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
                    value = MM_Call(prev.op, () => prev.value.BinOp(curr.value, prev.op.Type));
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

    private ValueRef MM_RefExpression()
    {
        Value array;
        // Is this an identifier?
        if (f_Lexer.Current.Type == TokenType.Identifier)
        {
            var id = f_Lexer.Current;
            // Is the next token an equals sign?
            f_Lexer.Next();
            if (f_Lexer.Current.Type == TokenType.Equal)
                return f_Interpreter.Variables.GetOrCreate(id.Operand);
            // No! Is this an array or function call?
            var close = f_Lexer.Current.Type switch
            {
                TokenType.LParen => TokenType.RParen,
                TokenType.LSqu => TokenType.RSqu,
                _ => throw MM_Err_Unexpected(id),
            };
            var couldBeFunc = f_Interpreter.Functions.TryGet(id.Operand, out var func);
            if (close != TokenType.RSqu && couldBeFunc)
            {
                // Gather arguments
                f_Lexer.Next();
                var args = MM_Arguments(close);
                // Call function
                f_FunctionContext.Arguments = args;
                array = MM_Call(id, () => func!(f_FunctionContext));
            }
            else
            {
                array = f_Interpreter.Variables[id.Operand].Value;
            }
        }
        // No! Is this parentheses?
        else if (f_Lexer.Current.Type == TokenType.LParen)
        {
            f_Lexer.Next();
            array = MM_Expression();
            MM_Match(TokenType.RParen);
            f_Lexer.Next();
        }
        // No!
        else throw MM_Err_Unexpected(f_Lexer.Current);
        // Compute array
        while (true)
        {
            // Extract index
            var close = f_Lexer.Current.Type switch
            {
                TokenType.LParen => TokenType.RParen,
                TokenType.LSqu => TokenType.RSqu,
                _ => throw MM_Err_Unexpected(f_Lexer.Current),
            };
            f_Lexer.Next();
            var indexes = MM_Arguments(close);
            // Is this an equals sign?
            if (f_Lexer.Current.Type == TokenType.Equal)
                return array.Index(indexes);
            // No!
            array = array.GetIndex(indexes);
        }
    }

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_PrePrimary(PreInterpretContext context)
    {
        // Is this a literal?
        if (context.Lexer.Current.Type == TokenType.Value)
        {
            // number | string
            context.Lexer.Next();
        }
        // No! Is this a variable or function call?
        else if (context.Lexer.Current.Type == TokenType.Identifier)
        {
            context.Lexer.Next();
        }
        // No! Is this a parenthesis block?
        else if (context.Lexer.Current.Type == TokenType.LParen)
        {
            context.Lexer.Next();
            MM_PreExpression(context);
            MM_PreMatch(context, TokenType.RParen);
            context.Lexer.Next();
        }
        // No! Is this a unary operator?
        else if (context.Lexer.Current.Type == TokenType.Plus || 
            context.Lexer.Current.Type == TokenType.Minus || 
            context.Lexer.Current.Type == TokenType.Not)
        {
            context.Lexer.Next();
            MM_PrePrimary(context);
        }
        // No!
        else
        {
            throw new BasicException("Unexpected token in primary!", context.Lexer.Current.Location);
        }
    }

    private Value MM_Primary()
    {
        Value prim = Value.Zero;
        if (f_Lexer.Current.Type == TokenType.Value)
        {
            // number | string
            prim = f_Lexer.Current.Value;
            f_Lexer.Next();
        }
        else if (f_Lexer.Current.Type == TokenType.Identifier)
        {
            var id = f_Lexer.Current;
            f_Lexer.Next();
            // Is this a function or array reference?
            var close = f_Lexer.Current.Type switch
            {
                TokenType.LParen => TokenType.RParen,
                TokenType.LSqu => TokenType.RSqu,
                _ => TokenType.Unknown,
            };
            if (close != TokenType.Unknown)
            {
                // Is this a function call?
                var couldBeFunc = f_Interpreter.Functions.TryGet(id.Operand, out var func);
                if (close != TokenType.RSqu && couldBeFunc)
                {
                    // Gather arguments
                    f_Lexer.Next();
                    var args = MM_Arguments(close);
                    // Call function
                    f_FunctionContext.Arguments = args;
                    prim = MM_Call(id, () => func!(f_FunctionContext));
                }
                // No! Make sure this a variable.
                else if (f_Interpreter.Variables.TryGet(id.Operand, out var primRef))
                    prim = primRef.Value;
                else throw MM_Err_UndeclaredVar(id);
            }
            // No! Make sure this a variable.
            else if (f_Interpreter.Variables.TryGet(id.Operand, out var primRef))
                prim = primRef.Value;
            else throw MM_Err_UndeclaredVar(id);
        }
        else if (f_Lexer.Current.Type == TokenType.LParen)
        {
            // '(' expr ')'
            f_Lexer.Next();
            prim = MM_Expression();
            MM_Match(TokenType.RParen);
            f_Lexer.Next();
        }
        else if (f_Lexer.Current.Type == TokenType.Plus || 
            f_Lexer.Current.Type == TokenType.Minus || 
            f_Lexer.Current.Type == TokenType.Not)
        {
            // unary operator
            // '-' | '+' primary
            var op = f_Lexer.Current.Type;
            var location = f_Lexer.Current.Location;
            f_Lexer.Next();
            // Perform operation
            try
            { prim = MM_Primary().UnaryOp(op); }
            catch (BasicException e) when (e.Line <= 0)
            { throw new BasicException(e.BaseMessage, location); }
        }
        else
        {
            throw new BasicException("Unexpected token in primary!", f_Lexer.Current.Location);
        }

        return prim;
    }

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_PreArguments(PreInterpretContext context, TokenType close)
    {
        if (context.Lexer.Current.Type != close)
        {
            while (true)
            {
                MM_PreExpression(context);
                if (context.Lexer.Current.Type == TokenType.Comma)
                {
                    context.Lexer.Next();
                    continue;
                }
                if (context.Lexer.Current.Type == close)
                    break;
            }
        }
        context.Lexer.Next();
    }

    private List<Value> MM_Arguments(TokenType close)
    {
        if (f_Lexer.Current.Type != close)
        {
            List<Value> args = [];
            while (true)
            {
                args.Add(MM_Expression());
                if (f_Lexer.Current.Type == close)
                    break;
                if (f_Lexer.Current.Type == TokenType.Comma)
                    f_Lexer.Next();
            }
            f_Lexer.Next();
            return args;
        }
        f_Lexer.Next();
        return [];
    }

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_CmdPreArguments(PreInterpretContext context)
    {
        if (!context.Lexer.Current.IsEOLOrColon())
        {
            while (true)
            {
                MM_PreExpression(context);
                if (context.Lexer.Current.Type == TokenType.Comma)
                {
                    context.Lexer.Next();
                    continue;
                }
                if (context.Lexer.Current.IsEOLOrColon())
                    break;
            }
        }
    }

    private List<Value> MM_CmdArguments()
    {
        if (!f_Lexer.Current.IsEOLOrColon())
        {
            List<Value> args = [];
            while (true)
            {
                args.Add(MM_Expression());
                if (f_Lexer.Current.IsEOLOrColon())
                    break;
                if (f_Lexer.Current.Type == TokenType.Comma)
                    f_Lexer.Next();
            }
            return args;
        }
        return [];
    }

    #endregion

    #region statements

    #region Let

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Pre_Let(PreInterpretContext context)
    {
        // Skip over left side
        if (context.Lexer.Current.Type == TokenType.Identifier)
            context.Lexer.Next();
        while (context.Lexer.Current.Type != TokenType.Equal)
        {
            var close = context.Lexer.Current.Type switch
            {
                TokenType.LParen => TokenType.RParen,
                TokenType.LSqu => TokenType.RSqu,
                _ => throw MM_Err_Unexpected(context.Lexer.Current),
            };
            context.Lexer.Next();
            MM_PreArguments(context, close);
        }
        context.Lexer.Next();
        // Skip over right side
        MM_PreExpression(context);
    }

    private void MM_St_Let()
    {
        // Look for variable name
        var valueRef = MM_RefExpression();
        // Look for equals sign
        MM_Match(TokenType.Equal);
        // Determine value
        f_Lexer.Next();
        valueRef.Value = MM_Expression();
    }

    #endregion

    #region Dim

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Pre_Dim(PreInterpretContext context)
    {
        // Look for variable name
        MM_PreMatch(context, TokenType.Identifier);
        // Look for open bracket
        context.Lexer.Next();
        var close = context.Lexer.Current.Type switch
        {
            TokenType.LParen => TokenType.RParen,
            TokenType.LSqu => TokenType.RSqu,
            _ => throw MM_Err_Unexpected(context.Lexer.Current),
        };
        // Skip over dimensions
        context.Lexer.Next();
        MM_PreArguments(context, close);
    }

    private void MM_St_Dim()
    {
        // Look for variable name
        MM_Match(TokenType.Identifier);
        var id = f_Lexer.Current;
        f_Lexer.Next();
        // Determine close bracket (we know this is the open bracket)
        var close = (f_Lexer.Current.Type == TokenType.LParen) ?
            TokenType.RParen : TokenType.RSqu;
        f_Lexer.Next();
        // Extract dimensions
        int[] dims = [..
            from rawDim in MM_Arguments(close)
            select MM_Call(id, () => {
                var v = CmdFuncUtil.ConvertToInt(rawDim);
                if (v < 0) throw new BasicException("Negative index.");
                return v; })];
        if (dims.Length > Value.MaxDims)
            throw new BasicException($"Exceeded {Value.MaxDims} dimensions.", id.Location);
        // Create array
        Value array = dims.Length switch
        {
            0 => new(new ValueArray1()),
            1 => new(new ValueArray1(dims[0])),
            2 => new(new ValueArray2(dims[0], dims[1])),
            3 => new(new ValueArray3(dims[0], dims[1], dims[2])),
            _ => new(new ValueArray4(dims[0], dims[1], dims[2], dims[3])),
        };
        f_Interpreter.Variables.GetOrCreate(id.Operand).Value = array;
    }

    #endregion

    #region Command

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Pre_Command(PreInterpretContext context)
    {
        var prev = context.Lexer[context.Lexer.CurrentIndex - 1];
        var cmd = context.Interpreter.Commands[prev.Operand];
        context.SkipContext.Keyword = prev;
        MM_Run(prev, () => cmd.Skip(context.SkipContext));
    }

    private void MM_St_Command()
    {
        var prev = f_Lexer[f_Lexer.CurrentIndex - 1];
        var cmd = f_Interpreter.Commands[prev.Operand];
        f_CommandContext.Keyword = prev;
        MM_Run(prev, () => cmd.Action(f_CommandContext));
    }

    #endregion

    #region Label

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Pre_Label(PreInterpretContext context)
    {
        var prev = context.Lexer[context.Lexer.CurrentIndex - 1];
        if (!context.Labels.TryAdd(prev.Operand, context.Lexer.Current.Location))
        {
            throw new BasicException(
                $"{prev.Operand} label has already been defined.", 
                prev.Location);
        }
        context.Lexer.Next();
    }

    private void MM_St_Label()
    {
        // We've already found all the labels
        f_Lexer.Next();
    }

    #endregion

    #region Goto

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Pre_Goto(PreInterpretContext context)
    {
        MM_PreMatch(context, TokenType.Identifier);
        context.Lexer.Next();
    }

    private void MM_St_Goto()
    {
        MM_Match(TokenType.Identifier);
        // Locate label
        var name = f_Lexer.Current;
        if (!f_Labels.TryGetValue(name.Operand, out var location))
            throw new BasicException($"No label named {name.Operand}.", name.Location);
        // Goto label
        f_Lexer.Goto(location);
    }

    #endregion

    #region Gosub

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Pre_Gosub(PreInterpretContext context)
    {
        MM_PreMatch(context, TokenType.Identifier);
        context.Lexer.Next();
    }

    private void MM_St_Gosub()
    {
        MM_Match(TokenType.Identifier);
        // Note label name
        var name = f_Lexer.Current;
        // Note return location
        f_Lexer.Next();
        var retloc = f_Lexer.Current.Location;
        // Locate label
        if (!f_Labels.TryGetValue(name.Operand, out var location))
            throw new BasicException($"No label named {name.Operand}.", name.Location);
        // Push onto stack
        f_SubStack.Add(retloc);
        // Goto label
        f_Lexer.Goto(location);
    }

    #endregion

    #region Return

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Pre_Return(PreInterpretContext context) { }

    private void MM_St_Return()
    {
        if (f_SubStack.Count > 0)
        {
            // Pop from stack
            var location = f_SubStack[^1];
            f_SubStack.RemoveAt(f_SubStack.Count - 1);
            // Return
            f_Lexer.Goto(location);
        }
        else
        {
            throw new BasicException(
                "Substack underflow.", 
                f_Lexer[f_Lexer.CurrentIndex - 1].Location);
        }
    }

    #endregion

    #region If

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Pre_If(PreInterpretContext context)
    {
        // Push to stack
        var prev = context.Lexer[context.Lexer.CurrentIndex - 1];
        context.IfStack.Add(prev);
        // Find rest of statement
        MM_PreExpression(context);
        MM_PreMatch(context, TokenType.Then);
        context.Lexer.Next();
    }

    private void MM_St_If()
    {
        bool conditionMet()
        {
            if ((bool)MM_Expression())
            {
                // Skip THEN token (no need to check; we know it's there)
                f_Lexer.Next();
                return true;
            }
            return false;
        }
        var prev = f_Lexer[f_Lexer.CurrentIndex - 1];
        if (!conditionMet())
        {
            while (true)
            {
                f_Lexer.Goto(f_Ifs[prev]);
                if (f_Lexer.Current.Type == TokenType.ElseIf)
                {
                    prev = f_Lexer.Current;
                    f_Lexer.Next();
                    if (conditionMet()) break;
                }
                else
                {
                    f_Lexer.Next();
                    break;
                }
            }
        }
    }

    #endregion

    #region Else

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Pre_Else(PreInterpretContext context)
    {
        var prev = context.Lexer[context.Lexer.CurrentIndex - 1];
        // Make sure last token was an IF or ELSEIF
        if (context.IfStack.Count == 0)
            throw MM_Err_Unexpected(prev);
        var ifToken = context.IfStack[^1];
        if (ifToken.Type != TokenType.If && ifToken.Type != TokenType.ElseIf)
            throw MM_Err_Unexpected(prev);
        // Add to ifs
        context.Ifs.Add(ifToken, prev.Location);
        // Update stack entry
        context.IfStack[^1] = prev;
    }

    private void MM_St_Else()
    {
        var prev = f_Lexer[f_Lexer.CurrentIndex - 1];
        // Skip to endif
        f_Lexer.Goto(f_Ifs[prev]);
        f_Lexer.Next();
    }

    #endregion

    #region ElseIf

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Pre_ElseIf(PreInterpretContext context)
    {
        var prev = context.Lexer[context.Lexer.CurrentIndex - 1];
        // Make sure last token was an IF or ELSEIF
        if (context.IfStack.Count == 0)
            throw MM_Err_Unexpected(prev);
        var ifToken = context.IfStack[^1];
        if (ifToken.Type != TokenType.If && ifToken.Type != TokenType.ElseIf)
            throw MM_Err_Unexpected(prev);
        // Add to ifs
        context.Ifs.Add(ifToken, prev.Location);
        // Update stack entry
        context.IfStack[^1] = prev;
        // Find rest of statement
        MM_PreExpression(context);
        MM_PreMatch(context, TokenType.Then);
        context.Lexer.Next();
    }

    private void MM_St_ElseIf()
    {
        var prev = f_Lexer[f_Lexer.CurrentIndex - 1];
        // Skip to endif
        while (true)
        {
            f_Lexer.Goto(f_Ifs[prev]);
            if (f_Lexer.Current.Type == TokenType.EndIf)
            {
                f_Lexer.Next();
                break;
            }
            prev = f_Lexer.Current;
        }
    }

    #endregion

    #region EndIf

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Pre_EndIf(PreInterpretContext context)
    {
        var prev = context.Lexer[context.Lexer.CurrentIndex - 1];
        // Make sure last token was an IF, ELSE, or ELSEIF
        if (context.IfStack.Count == 0)
            throw MM_Err_Unexpected(prev);
        var ifToken = context.IfStack[^1];
        if (ifToken.Type != TokenType.If && ifToken.Type != TokenType.Else && ifToken.Type != TokenType.ElseIf)
            throw MM_Err_Unexpected(prev);
        // Add to ifs
        context.Ifs.Add(ifToken, prev.Location);
        // Pop from stack
        context.IfStack.RemoveAt(context.IfStack.Count - 1);
    }

    private void MM_St_EndIf() { }

    #endregion

    #region For

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Pre_For(PreInterpretContext context)
    {
        // Push to stack
        var prev = context.Lexer[context.Lexer.CurrentIndex - 1];
        context.ForStack.Add(prev);
        // Variable
        MM_PreMatch(context, TokenType.Identifier);
        context.Lexer.Next();
        // Initial value
        MM_PreMatch(context, TokenType.Equal);
        context.Lexer.Next();
        MM_PreExpression(context);
        // Last value
        MM_PreMatch(context, TokenType.To);
        context.Lexer.Next();
        MM_PreExpression(context);
        // Is there an explicit step amount?
        if (context.Lexer.Current.Type == TokenType.Step)
        {
            context.Lexer.Next();
            MM_PreExpression(context);
        }
    }

    private void MM_St_For()
    {
        var prev = f_Lexer[f_Lexer.CurrentIndex - 1];
        try
        {
            // Determine end of block
            var blockEnd = f_Fors[prev];
            // Variable
            var varName = f_Lexer.Current.Operand;
            f_Lexer.Next();
            // Initial value
            f_Lexer.Next(); // We already know equals sign is there
            var initValue = MM_Expression();
            f_Interpreter.Variables.GetOrCreate(varName).Value = initValue;
            // Last value
            f_Lexer.Next(); // We already know TO keyword is there
            var to = MM_Expression();
            // Determine step
            Value step;
            if (f_Lexer.Current.Type == TokenType.Step)
            {
                f_Lexer.Next();
                step = MM_Expression();
            }
            else
            {
                step = Value.One;
            }
            // Evaluate expression
            if (!MM_EvaluateFor(initValue, to, step))
                f_Lexer.Goto(blockEnd);
            // Push to stack
            f_ForStack.Add(new(varName, to, step, f_Lexer.Current.Location, blockEnd));
        }
        catch (BasicException e) when (e.Line <= 0)
        {
            throw new BasicException(e.BaseMessage, prev.Location);
        }
    }

    #endregion

    #region Next

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Pre_Next(PreInterpretContext context)
    {
        var prev = context.Lexer[context.Lexer.CurrentIndex - 1];
        // Make sure were in a FOR loop
        if (context.ForStack.Count == 0)
            throw MM_Err_Unexpected(prev);
        // Is there a variable next to NEXT?
        if (context.Lexer.Current.Type == TokenType.Identifier)
            context.Lexer.Next();
        // Add to fors
        var forToken = context.ForStack[^1];
        context.Fors.Add(forToken, context.Lexer.Current.Location);
        // Pop from stack
        context.ForStack.RemoveAt(context.ForStack.Count - 1);
    }

    private void MM_St_Next()
    {
        if (f_ForStack.Count == 0)
            throw MM_Err_Unexpected(f_Lexer[f_Lexer.CurrentIndex - 1]);
        var stackItem = f_ForStack[^1];
        // Is there a variable specified?
        if (f_Lexer.Current.Type == TokenType.Identifier)
        {
            if (f_Lexer.Current.Operand != stackItem.VarName)
            {
                throw new BasicException(string.Format(
                    "Expected the variable {0}; got {1}.",
                    stackItem.VarName, f_Lexer.Current.Operand),
                    f_Lexer.Current.Location);
            }
            f_Lexer.Next();
        }
        // Continue with loop
        MM_St_Continue();
    }

    #endregion

    #region Continue

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Pre_Continue(PreInterpretContext context) { }

    private void MM_St_Continue()
    {
        if (f_ForStack.Count == 0)
            throw MM_Err_Unexpected(f_Lexer[f_Lexer.CurrentIndex - 1]);
        var stackItem = f_ForStack[^1];
        try
        {
            // Increment (or decrement)
            var valueRef = f_Interpreter.Variables[stackItem.VarName];
            valueRef.Value = valueRef.Value.BinOp(stackItem.Step, TokenType.Plus);
            // Evaluate expression
            if (MM_EvaluateFor(valueRef.Value, stackItem.To, stackItem.Step))
            {
                // Goto beginning of loop
                f_Lexer.Goto(stackItem.BlockBeg);
            }
            else
            {
                // Goto end of loop
                f_Lexer.Goto(stackItem.BlockEnd);
                // Pop from stack
                f_ForStack.RemoveAt(f_ForStack.Count - 1);
            }
        }
        catch (BasicException e) when (e.Line <= 0)
        {
            // Find FOR token
            f_Lexer.Goto(stackItem.BlockBeg);
            do { f_Lexer.Prev(); }
            while (f_Lexer.Current.Type != TokenType.For);
            // Throw exception
            throw new BasicException(e.BaseMessage, f_Lexer.Current.Location);
        }
    }

    #endregion

    #region Break

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Pre_Break(PreInterpretContext context) { }

    private void MM_St_Break()
    {
        if (f_ForStack.Count == 0)
            throw MM_Err_Unexpected(f_Lexer[f_Lexer.CurrentIndex - 1]);
        // Goto end of loop
        f_Lexer.Goto(f_ForStack[^1].BlockEnd);
        // Pop from stack
        f_ForStack.RemoveAt(f_ForStack.Count - 1);
    }

    #endregion

    #endregion

    #region methods

    /// <remarks>
    ///     Assume
    ///     <br/>- <paramref name="interpreter"/> is not null
    ///     <br/><br/>
    ///     Also accessed by <see cref="Interpreter"/>
    /// </remarks>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="code"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    public static void Execute(Interpreter interpreter, string code)
    {
        try
        {
            InterpreterContext context = new(interpreter, code); 
            context.MM_Execute();
        }
        catch when (code is null) 
        { throw new ArgumentNullException(code); }
    }

    #endregion
}