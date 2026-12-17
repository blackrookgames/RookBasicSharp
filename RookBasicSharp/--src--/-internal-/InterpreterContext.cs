using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;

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
            f_Lexer = new(interpreter, input);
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
            { TokenType.Caret, 4 }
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
        return new BasicException($"Unexpected {token.Type}", token.Location);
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
                case TokenType.Command:
                    context.SkipContext.Keyword = keyword;
                    context.Interpreter.Commands[keyword.Operand].Skip(context.SkipContext);
                    break;
                case TokenType.End:
                    break;
                case TokenType.Let:
                    MM_Pre_Let(context);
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
                    if (lexer.Current.Type == TokenType.Equal)
                    {
                        lexer.Prev();
                        MM_Pre_Let(context);
                    }
                    else if (lexer.Current.Type == TokenType.Colon)
                    {
                        MM_Pre_Label(context);
                    }
                    else
                    {
                        throw new BasicException(
                            "Unexpected identifier.", 
                            keyword.Location);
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

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_PreMatch(PreInterpretContext context, TokenType type)
    {
        // check if current token is what we expect it to be
        if (context.Lexer.Current.Type == type) return;
        throw new BasicException(
            $"Expected {type}; got {context.Lexer.Current.Type}.", 
            context.Lexer.Current.Location);
    }

    private static void MM_PreExpression(PreInterpretContext context)
    {
        MM_PrePrimary(context);
        while (true)
        {
            Token op = context.Lexer.Current;
            // Is operator an actual operator?
            if (!PRECEDENS.TryGetValue(op.Type, out var prec)) break;
            // Yes! Get right-hand side
            context.Lexer.Next();
            MM_PrePrimary(context);
        }
    }

    private static void MM_PrePrimary(PreInterpretContext context)
    {
        // Is this a literal?
        if (context.Lexer.Current.Type == TokenType.Value)
        {
            // number | string
            context.Lexer.Next();
        }
        // No! Is this a variable or function call
        else if (context.Lexer.Current.Type == TokenType.Identifier)
        {
            context.Lexer.Next();
            // Is this a function call?
            if (context.Lexer.Current.Type == TokenType.LParen)
            {
                while (true)
                {
                    context.Lexer.Next();
                    if (context.Lexer.Current.Type != TokenType.RParen)
                    {
                        MM_PreExpression(context);
                        if (context.Lexer.Current.Type == TokenType.Comma)
                            continue;
                    }
                    break;
                }
                context.Lexer.Next();
            }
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

    private void MM_Execute()
    {
        // Execute till there's nothing left
        f_Lexer.Goto(0);
        while ((f_Lexer.CurrentIndex + 1) < f_Lexer.Count)
            MM_Statement();
    }

    private void MM_Match(TokenType type)
    {
        // check if current token is what we expect it to be
        if (f_Lexer.Current.Type == type) return;
        throw new BasicException(
            $"Expected {type}; got {f_Lexer.Current.Type}.", 
            f_Lexer.Current.Location);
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
            case TokenType.Command:
                f_CommandContext.Keyword = keyword;
                f_Interpreter.Commands[keyword.Operand].Action(f_CommandContext);
                break;
            case TokenType.End:
                f_Lexer.Goto(f_Lexer.Count - 1);
                break;
            case TokenType.Let:
                MM_St_Let();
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
                if (f_Lexer.Current.Type == TokenType.Equal)
                {
                    f_Lexer.Prev();
                    MM_St_Let();
                }
                else if (f_Lexer.Current.Type == TokenType.Colon)
                {
                    MM_St_Label();
                }
                else
                {
                    throw new BasicException(
                        "Unexpected identifier.", 
                        keyword.Location);
                }
                break;
            default:
                throw new BasicException(
                    $"Expect keyword; got {keyword.Type}", 
                    keyword.Location);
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

        if (f_Lexer.Current.Type == TokenType.Value)
        {
            // number | string
            prim = f_Lexer.Current.Value;
            f_Lexer.Next();
        }
        else if (f_Lexer.Current.Type == TokenType.Identifier)
        {
            // Is this a variable?
            if (!f_Interpreter.Variables.TryGet(f_Lexer.Current.Operand, out prim))
            {
                // No! Is it a function?
                if (f_Interpreter.Functions.TryGet(f_Lexer.Current.Operand, out var func))
                {
                    var name = f_Lexer.Current.Operand;
                    var location = f_Lexer.Current.Location;
                    List<Value> args = [];
                    f_Lexer.Next();
                    MM_Match(TokenType.LParen);

                start:
                    f_Lexer.Next();
                    if (f_Lexer.Current.Type != TokenType.RParen)
                    {
                        args.Add(MM_Expression());
                        if (f_Lexer.Current.Type == TokenType.Comma)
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
                    throw new BasicException(
                        $"Undeclared variable: {f_Lexer.Current.Operand}",
                        f_Lexer.Current.Location);
                }
            }
            f_Lexer.Next();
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

    private static bool MM_EvaluateFor(Value value, Value to, Value step)
    {
        if ((bool)step.BinOp(Value.Zero, TokenType.More))
            return (bool)value.BinOp(to, TokenType.LessEqual);
        return (bool)value.BinOp(to, TokenType.MoreEqual);
    }

    #endregion

    #region statements

    #region Let

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Pre_Let(PreInterpretContext context)
    {
        // Look for variable name
        MM_PreMatch(context, TokenType.Identifier);
        // Look for equals sign
        context.Lexer.Next();
        MM_PreMatch(context, TokenType.Equal);
        // Skip over value
        context.Lexer.Next();
        MM_PreExpression(context);
    }

    private void MM_St_Let()
    {
        // Look for variable name
        MM_Match(TokenType.Identifier);
        string id = f_Lexer.Current.Operand;
        // Look for equals sign
        f_Lexer.Next();
        MM_Match(TokenType.Equal);
        // Determine value
        f_Lexer.Next();
        f_Interpreter.Variables.Set(id, MM_Expression());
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
            f_Interpreter.Variables.Set(varName, initValue);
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
            var newValue = f_Interpreter.Variables[stackItem.VarName].BinOp(
                stackItem.Step, TokenType.Plus);
            f_Interpreter.Variables.Set(stackItem.VarName, newValue);
            // Evaluate expression
            if (MM_EvaluateFor(newValue, stackItem.To, stackItem.Step))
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