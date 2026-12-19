using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Linq;

namespace RookBasicSharp;

internal class InterpreterContext
{
    #region nested 1

    private class PreLocalVarCollection : IReadOnlyCollection<string>
    {
        #region fields

        private readonly HashSet<string> f_Names = [];
        private readonly List<string> f_Inputs = [];
        private readonly List<string> f_Outputs = [];

        #endregion

        #region properties

        /// <summary>Number of input variables</summary>
        public int InputCount => f_Inputs.Count;

        /// <summary>Number of output variables</summary>
        public int OutputCount => f_Outputs.Count;

        #endregion

        #region methods

        /// <summary>Attempts to add the specified variable name</summary>
        /// <param name="varName">Variable name</param>
        /// <returns>Whether or not successful</returns>
        public bool Add(string? varName)
        {
            if (varName is null) return false;
            return f_Names.Add(varName);
        }

        /// <summary>Attempts to add the specified variable name as an input argument</summary>
        /// <param name="varName">Variable name</param>
        /// <returns>Whether or not successful</returns>
        public bool AddInput(string? varName)
        {
            if (Add(varName))
            {
                f_Inputs.Add(varName!);
                return true;
            }
            return false;
        }

        /// <summary>Attempts to add the specified variable name as an output argument</summary>
        /// <param name="varName">Variable name</param>
        /// <returns>Whether or not successful</returns>
        public bool AddOutput(string? varName)
        {
            if (Add(varName))
            {
                f_Outputs.Add(varName!);
                return true;
            }
            return false;
        }

        /// <summary>Gets all variable names</summary>
        /// <returns>All variable names</returns>
        public ImmutableHashSet<string> GetVars() => [.. f_Names];

        /// <summary>Gets input variable names</summary>
        /// <returns>Input variable names</returns>
        public ImmutableArray<string> GetInputs() => [.. f_Inputs];

        /// <summary>Gets output variable names</summary>
        /// <returns>Output variable names</returns>
        public ImmutableArray<string> GetOutputs() => [.. f_Outputs];

        #endregion

        #region IReadOnlyCollection

        /// <summary>Number of local variables</summary>
        public int Count => f_Names.Count;

        /// <summary>Gets an enumerator thru the local variable names</summary>
        /// <returns>Enumerator thru the local variable names</returns>
        public IEnumerator<string> GetEnumerator() => f_Names.GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => f_Names.GetEnumerator();

        #endregion
    }

    private class LocalVarCollection : IReadOnlyCollection<string>
    {
        #region init

        /// <summary>Initializer for <see cref="LocalVarCollection"/></summary>
        /// <param name="localVars">Local variables</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="localVars"/> is null
        /// </exception>
        public LocalVarCollection(PreLocalVarCollection localVars)
        {
            try
            {
                Vars = localVars.GetVars();
                Inputs = localVars.GetInputs();
                Outputs = localVars.GetOutputs();
            }
            catch when (localVars is null)
            { throw new ArgumentNullException(nameof(localVars)); }
        }

        #endregion

        #region properties

        /// <summary>All variable names</summary>
        public ImmutableHashSet<string> Vars { get; }

        /// <summary>Input variable names</summary>
        public ImmutableArray<string> Inputs { get; }

        /// <summary>Output variable names</summary>
        public ImmutableArray<string> Outputs { get; }

        #endregion
        
        #region IReadOnlyCollection

        /// <summary>Number of variables</summary>
        public int Count => Vars.Count;

        /// <summary>Gets an enumerator thru the variable names</summary>
        /// <returns>Enumerator thru the variable names</returns>
        public IEnumerator<string> GetEnumerator() => Vars.GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => Vars.GetEnumerator();

        #endregion
    }

    private class PreScopeDef
    {
        public LineColumnCoord Def { get; set; }
        public LineColumnCoord Entry { get; set; }
        public LineColumnCoord Exit { get; set; } // Location after ENDDEF
        public Dictionary<Token, LineColumnCoord> Ifs { get; } = [];
        public Dictionary<Token, LineColumnCoord> Fors { get; } = [];
        public Dictionary<string, LineColumnCoord> Labels { get; } = [];
        public PreLocalVarCollection LocalVars { get; } = [];
        public Dictionary<UserDefinedHeader, ScopeDef> NestedScopes { get; } = [];
        public QuickStack<Token> Stack { get; } = new();
    }

    private class ScopeDef
    {
        #region init

        /// <summary>Initializer for <see cref="ScopeDef"/></summary>
        /// <param name="preScope">Pre-interpretation scope</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="preScope"/> is null
        /// </exception>
        /// <exception cref="BasicException">
        ///     <paramref name="preScope"/>.Stack is not empty
        /// </exception>
        public ScopeDef(PreScopeDef preScope)
        {
            try
            {
                // Make sure stack is empty
                if (preScope.Stack.Count > 0)
                {
                    string message = preScope.Stack.Current!.Type switch
                    {
                        TokenType.Def => "DEF without ENDDEF.",
                        TokenType.If => "If without ENDIF.",
                        TokenType.Else => "ELSE without ENDIF.",
                        TokenType.ElseIf => "ELSEIF without ENDIF.",
                        TokenType.For => "FOR without NEXT.",
                        _ => "",
                    };
                    throw new BasicException(message, preScope.Stack.Current!.Location);
                }
                // Set properties
                Def = preScope.Def;
                Entry = preScope.Entry;
                Exit = preScope.Exit;
                Ifs = preScope.Ifs.ToImmutableDictionary();
                Fors = preScope.Fors.ToImmutableDictionary();
                Labels = preScope.Labels.ToImmutableDictionary();
                LocalVars = new(preScope.LocalVars);
                NestedScopes = preScope.NestedScopes.ToImmutableDictionary();
                Redirects = new Dictionary<LineColumnCoord, LineColumnCoord>(
                    from scope in NestedScopes
                    select new KeyValuePair<LineColumnCoord, LineColumnCoord>(
                        scope.Value.Def, scope.Value.Exit
                    )).ToImmutableDictionary();
            }
            catch when (preScope is null)
            { throw new ArgumentNullException(nameof(preScope)); }
        }

        #endregion

        #region properties

        public LineColumnCoord Def { get; }
        public LineColumnCoord Entry { get; }
        public LineColumnCoord Exit { get; } // Location after ENDDEF
        public ImmutableDictionary<Token, LineColumnCoord> Ifs { get; }
        public ImmutableDictionary<Token, LineColumnCoord> Fors { get; }
        public ImmutableDictionary<string, LineColumnCoord> Labels { get; }
        public LocalVarCollection LocalVars { get; }
        public ImmutableDictionary<UserDefinedHeader, ScopeDef> NestedScopes { get; }
        public ImmutableDictionary<LineColumnCoord, LineColumnCoord> Redirects { get; }

        #endregion
    }

    private class PreInterpretContext
    {
        #region init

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
            Stack = new();
        }

        #endregion

        #region properties

        public CommandSkipContext SkipContext { get; }
        public Interpreter Interpreter { get; }
        public Lexer Lexer { get; }
        public QuickStack<KeyValuePair<UserDefinedHeader, PreScopeDef>> Stack { get; }

        #endregion
    }

    #endregion

    #region nested 2

    private readonly struct ForStackItem(string varName, Value to, Value step, 
        LineColumnCoord blockBeg, LineColumnCoord blockEnd)
    {
        public string VarName { get; } = varName;
        public Value To { get; } = to;
        public Value Step { get; } = step;
        public LineColumnCoord BlockBeg { get; } = blockBeg;
        public LineColumnCoord BlockEnd { get; } = blockEnd;
    }

    /// <remarks>
    ///     Assume
    ///     <br/>- <paramref name="def"/> is not null
    /// </remarks>
    private class Scope(ScopeDef def)
    {
        public ScopeDef Def { get; } = def;
        public QuickStack<LineColumnCoord> SubStack { get; } = new();
        public QuickStack<ForStackItem> ForStack { get; } = new();
        public bool Exit { get; set; } = false;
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
        public InterpreterCommandArguments GetArguments() => f_Context.MM_CmdArguments();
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
            f_Stack = new();
            // Create global scope
            MM_PreInterpret(f_Interpreter, f_Lexer, out var global);
            f_Stack.Push(new(global));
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
    private readonly QuickStack<Scope> f_Stack;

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
        out ScopeDef global)
    {
        PreInterpretContext context = new(interpreter, lexer);
        PreScopeDef _global = new();
        context.Stack.Push(new(default, _global));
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
                case TokenType.Def:
                    MM_Pre_Def(context);
                    break;
                case TokenType.EndDef:
                    MM_Pre_EndDef(context);
                    break;
                case TokenType.Local:
                    MM_Pre_Local(context);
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
        // Make sure stack has one
        if (context.Stack.Count > 1)
        {
            (var name, var scope) = context.Stack.Current!;
            throw new BasicException(
                $"{name} is missing {TokenType.EndDef}.", 
                scope.Entry);
        }
        // Success!!!
        global = new(_global);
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
            case TokenType.Def:
                MM_St_Def();
                break;
            case TokenType.EndDef:
                MM_St_EndDef();
                break;
            case TokenType.Local:
                MM_St_Local();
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
        // Input arguments
        if (!(context.Lexer.Current.IsEOLOrColon() || 
            context.Lexer.Current.Type == TokenType.Out))
        {
            while (true)
            {
                MM_PreExpression(context);
                if (context.Lexer.Current.IsEOLOrColon())
                    break;
                if (context.Lexer.Current.Type == TokenType.Out)
                    break;
                if (context.Lexer.Current.Type != TokenType.Comma)
                    throw MM_Err_Unexpected(context.Lexer.Current);
                context.Lexer.Next();
            }
        }
        // Output arguments
        if (context.Lexer.Current.Type == TokenType.Out)
        {
            context.Lexer.Next();
            if (context.Lexer.Current.Type == TokenType.Identifier)
            {
                while (true)
                {
                    MM_PreMatch(context, TokenType.Identifier);
                    context.Lexer.Next();
                    if (context.Lexer.Current.IsEOLOrColon())
                        break;
                    if (context.Lexer.Current.Type != TokenType.Comma)
                        throw MM_Err_Unexpected(context.Lexer.Current);
                    context.Lexer.Next();
                }
            }
        }
        else if (!context.Lexer.Current.IsEOLOrColon())
            throw MM_Err_Unexpected(context.Lexer.Current);
    }

    private InterpreterCommandArguments MM_CmdArguments()
    {
        // Input arguments
        List<Value> input = [];
        if (!(f_Lexer.Current.IsEOLOrColon() || f_Lexer.Current.Type == TokenType.Out))
        {
            while (true)
            {
                input.Add(MM_Expression());
                if (f_Lexer.Current.IsEOLOrColon())
                    break;
                if (f_Lexer.Current.Type == TokenType.Out)
                    break;
                if (f_Lexer.Current.Type != TokenType.Comma)
                    throw MM_Err_Unexpected(f_Lexer.Current);
                f_Lexer.Next();
            }
        }
        // Output arguments
        List<string> output = [];
        if (f_Lexer.Current.Type == TokenType.Out)
        {
            f_Lexer.Next();
            if (f_Lexer.Current.Type == TokenType.Identifier)
            {
                while (true)
                {
                    MM_Match(TokenType.Identifier);
                    output.Add(f_Lexer.Current.Operand);
                    f_Lexer.Next();
                    if (f_Lexer.Current.IsEOLOrColon())
                        break;
                    if (f_Lexer.Current.Type != TokenType.Comma)
                        throw MM_Err_Unexpected(f_Lexer.Current);
                    f_Lexer.Next();
                }
            }
        }
        else if (!f_Lexer.Current.IsEOLOrColon())
            throw MM_Err_Unexpected(f_Lexer.Current);
        // Success!!!
        return new(input, output);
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
        var scope = context.Stack!.Current!.Value;
        if (!scope.Labels.TryAdd(prev.Operand, context.Lexer.Current.Location))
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
        var scope = f_Stack.Current!;
        // Locate label
        var name = f_Lexer.Current;
        if (!scope.Def.Labels.TryGetValue(name.Operand, out var location))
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
        var scope = f_Stack.Current!;
        // Note label name
        var name = f_Lexer.Current;
        // Note return location
        f_Lexer.Next();
        var retloc = f_Lexer.Current.Location;
        // Locate label
        if (!scope.Def.Labels.TryGetValue(name.Operand, out var location))
            throw new BasicException($"No label named {name.Operand}.", name.Location);
        // Push onto stack
        scope.SubStack.Push(retloc);
        // Goto label
        f_Lexer.Goto(location);
    }

    #endregion

    #region Return

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Pre_Return(PreInterpretContext context)
    {
        if (!context.Lexer.Current.IsEOLOrColon())
            MM_PreExpression(context);
    }

    private void MM_St_Return()
    {
        var scope = f_Stack.Current!;
        if (scope.SubStack.Count > 0)
        {
            f_Lexer.Goto(scope.SubStack.Pop());
        }
        else
        {
            throw new BasicException(
                "Substack underflow.", 
                f_Lexer[f_Lexer.CurrentIndex - 1].Location);
        }
    }

    #endregion

    #region Def

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Pre_Def(PreInterpretContext context)
    {
        var prev = context.Lexer[context.Lexer.CurrentIndex - 1];
        // Item name
        MM_PreMatch(context, TokenType.Identifier);
        var name = context.Lexer.Current;
        context.Lexer.Next();
        // Get header
        UserDefinedHeader header;
        PreScopeDef newScope = new() { Def = prev.Location, };
        if (context.Lexer.Current.Type == TokenType.LParen)
        {
            context.Lexer.Next();
            // Variable length?
            if (context.Lexer.Current.Type == TokenType.Asterisk)
            {
                header = new(name.Operand, -1, 1);
                context.Lexer.Next();
                MM_PreMatch(context, TokenType.RParen);
                context.Lexer.Next();
            }
            // No! Are there any parameters?
            else if (context.Lexer.Current.Type != TokenType.RParen)
            {
                while (true)
                {
                    // Parameter
                    MM_PreMatch(context, TokenType.Identifier);
                    if (!newScope.LocalVars.AddInput(context.Lexer.Current.Operand))
                    {
                        throw new BasicException(
                            "Duplicate parameter names.", 
                            context.Lexer.Current.Location);
                    }
                    context.Lexer.Next();
                    // Delimiter
                    if (context.Lexer.Current.Type == TokenType.RParen)
                        break;
                    MM_PreMatch(context, TokenType.Comma);
                    context.Lexer.Next();
                }
                context.Lexer.Next();
                header = new(name.Operand, newScope.LocalVars.InputCount, 1);
            }
            // No!
            else
            {
                header = new(name.Operand, 0, 1);
            }
        }
        else if (!context.Lexer.Current.IsEOLOrColon())
        {
            // Inputs
            int inputCount;
            if (context.Lexer.Current.Type == TokenType.Asterisk)
            {
                context.Lexer.Next();
                inputCount = -1;
            }
            else if (!(context.Lexer.Current.IsEOLOrColon() || 
                context.Lexer.Current.Type == TokenType.Out))
            {
                while (true)
                {
                    // Parameter
                    MM_PreMatch(context, TokenType.Identifier);
                    if (!newScope.LocalVars.AddInput(context.Lexer.Current.Operand))
                    {
                        throw new BasicException(
                            "Duplicate parameter names.", 
                            context.Lexer.Current.Location);
                    }
                    context.Lexer.Next();
                    // Delimiter
                    if (context.Lexer.Current.IsEOLOrColon())
                        break;
                    if (context.Lexer.Current.Type == TokenType.Out)
                        break;
                    MM_PreMatch(context, TokenType.Comma);
                    context.Lexer.Next();
                }
                inputCount = newScope.LocalVars.InputCount;
            }
            else
            {
                inputCount = 0;
            }
            // Outputs
            int outputCount;
            if (context.Lexer.Current.Type == TokenType.Out)
            {
                context.Lexer.Next();
                if (context.Lexer.Current.Type == TokenType.Asterisk)
                {
                    context.Lexer.Next();
                    outputCount = -1;
                }
                else if (!context.Lexer.Current.IsEOLOrColon())
                {
                    while (true)
                    {
                        // Parameter
                        MM_PreMatch(context, TokenType.Identifier);
                        if (!newScope.LocalVars.AddOutput(context.Lexer.Current.Operand))
                        {
                            throw new BasicException(
                                "Duplicate parameter names.", 
                                context.Lexer.Current.Location);
                        }
                        context.Lexer.Next();
                        // Delimiter
                        if (context.Lexer.Current.IsEOLOrColon())
                            break;
                        if (context.Lexer.Current.Type == TokenType.Out)
                            break;
                        MM_PreMatch(context, TokenType.Comma);
                        context.Lexer.Next();
                    }
                    outputCount = newScope.LocalVars.OutputCount;
                }
                else
                {
                    outputCount = 0;
                }
            }
            else
            {
                outputCount = 0;
            }
            header = new(name.Operand, inputCount, outputCount);
        }
        else
        {
            header = new(name.Operand, 0, 0);
        }
        // Push to stack
        newScope.Entry = context.Lexer.Current.Location;
        context.Stack.Push(new(header, newScope));
    }

    private void MM_St_Def()
    {
        var prev = f_Lexer[f_Lexer.CurrentIndex - 1];
        f_Lexer.Goto(f_Stack.Current!.Def.Redirects[prev.Location]);
    }

    #endregion

    #region EndDef

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Pre_EndDef(PreInterpretContext context)
    {
        if (context.Stack.Count == 1)
            throw MM_Err_Unexpected(context.Lexer[context.Lexer.CurrentIndex - 1]);
        // Exit scope
        var preScope = context.Stack.Pop();
        preScope.Value.Exit = context.Lexer.Current.Location;
        context.Stack.Current!.Value.NestedScopes.Add(preScope.Key, new(preScope.Value));
        
    }

    private void MM_St_EndDef() { }

    #endregion

    #region Local

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Pre_Local(PreInterpretContext context) { }

    private void MM_St_Local() { }

    #endregion

    #region If

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Pre_If(PreInterpretContext context)
    {
        var scope = context.Stack.Current!.Value;
        // Push to stack
        var prev = context.Lexer[context.Lexer.CurrentIndex - 1];
        scope.Stack.Push(prev);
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
        var scope = f_Stack.Current!;
        var prev = f_Lexer[f_Lexer.CurrentIndex - 1];
        if (!conditionMet())
        {
            while (true)
            {
                f_Lexer.Goto(scope.Def.Ifs[prev]);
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
        var scope = context.Stack.Current!.Value;
        // Make sure last token was an IF or ELSEIF
        if (!scope.Stack.TryPop(out var ifToken))
            throw MM_Err_Unexpected(prev);
        if (ifToken.Type != TokenType.If && ifToken.Type != TokenType.ElseIf)
            throw MM_Err_Unexpected(prev);
        // Add to ifs
        scope.Ifs.Add(ifToken, prev.Location);
        // Update stack
        scope.Stack.Push(prev);
    }

    private void MM_St_Else()
    {
        var prev = f_Lexer[f_Lexer.CurrentIndex - 1];
        var scope = f_Stack.Current!;
        // Skip to endif
        f_Lexer.Goto(scope.Def.Ifs[prev]);
        f_Lexer.Next();
    }

    #endregion

    #region ElseIf

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Pre_ElseIf(PreInterpretContext context)
    {
        var prev = context.Lexer[context.Lexer.CurrentIndex - 1];
        var scope = context.Stack.Current!.Value;
        // Make sure last token was an IF or ELSEIF
        if (!scope.Stack.TryPop(out var ifToken))
            throw MM_Err_Unexpected(prev);
        if (ifToken.Type != TokenType.If && ifToken.Type != TokenType.ElseIf)
            throw MM_Err_Unexpected(prev);
        // Add to ifs
        scope.Ifs.Add(ifToken, prev.Location);
        // Update stack
        scope.Stack.Push(prev);
        // Find rest of statement
        MM_PreExpression(context);
        MM_PreMatch(context, TokenType.Then);
        context.Lexer.Next();
    }

    private void MM_St_ElseIf()
    {
        var prev = f_Lexer[f_Lexer.CurrentIndex - 1];
        var scope = f_Stack.Current!;
        // Skip to endif
        while (true)
        {
            f_Lexer.Goto(scope.Def.Ifs[prev]);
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
        var scope = context.Stack.Current!.Value;
        // Make sure last token was an IF, ELSE, or ELSEIF
        if (!scope.Stack.TryPop(out var ifToken))
            throw MM_Err_Unexpected(prev);
        if (ifToken.Type != TokenType.If && ifToken.Type != TokenType.Else && ifToken.Type != TokenType.ElseIf)
            throw MM_Err_Unexpected(prev);
        // Add to ifs
        scope.Ifs.Add(ifToken, prev.Location);
    }

    private void MM_St_EndIf() { }

    #endregion

    #region For

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Pre_For(PreInterpretContext context)
    {
        // Push to stack
        var prev = context.Lexer[context.Lexer.CurrentIndex - 1];
        var scope = context.Stack.Current!.Value;
        scope.Stack.Push(prev);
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
        var scope = f_Stack.Current!;
        try
        {
            // Determine end of block
            var blockEnd = scope.Def.Fors[prev];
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
            scope.ForStack.Push(new(varName, to, step, f_Lexer.Current.Location, blockEnd));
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
        var scope = context.Stack.Current!.Value;
        // Make sure were in a FOR loop
        if (!scope.Stack.TryPop(out var forToken))
            throw MM_Err_Unexpected(prev);
        if (forToken.Type != TokenType.For)
            throw MM_Err_Unexpected(prev);
        // Is there a variable next to NEXT?
        if (context.Lexer.Current.Type == TokenType.Identifier)
            context.Lexer.Next();
        // Add to fors
        scope.Fors.Add(forToken, context.Lexer.Current.Location);
    }

    private void MM_St_Next()
    {
        var scope = f_Stack.Current!;
        if (scope.ForStack.Count == 0)
            throw MM_Err_Unexpected(f_Lexer[f_Lexer.CurrentIndex - 1]);
        // Is there a variable specified?
        if (f_Lexer.Current.Type == TokenType.Identifier)
        {
            if (f_Lexer.Current.Operand != scope.ForStack.Current.VarName)
            {
                throw new BasicException(string.Format(
                    "Expected the variable {0}; got {1}.",
                    scope.ForStack.Current.VarName, f_Lexer.Current.Operand),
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
        var scope = f_Stack.Current!;
        if (scope.ForStack.Count == 0)
            throw MM_Err_Unexpected(f_Lexer[f_Lexer.CurrentIndex - 1]);
        var stackItem = scope.ForStack.Current!;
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
                scope.ForStack.Pop();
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
        var scope = f_Stack.Current!;
        if (!scope.ForStack.TryPop(out var stackItem))
            throw MM_Err_Unexpected(f_Lexer[f_Lexer.CurrentIndex - 1]);
        // Goto end of loop
        f_Lexer.Goto(stackItem.BlockEnd);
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