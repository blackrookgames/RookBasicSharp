using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;

namespace RookBasicSharp;

internal partial class InterpreterContext
{
    #region init

    private InterpreterContext(Interpreter interpreter, string code, int stackSize,
        [CallerArgumentExpression(nameof(interpreter))] string? interpreterParam = null,
        [CallerArgumentExpression(nameof(code))] string? codeParam = null,
        [CallerArgumentExpression(nameof(stackSize))] string? stackSizeParam = null)
    {
        ArgumentNullException.ThrowIfNull(interpreter, paramName: interpreterParam);
        ArgumentNullException.ThrowIfNull(code, paramName: codeParam);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(stackSize, paramName: stackSizeParam);
        // Interpreter
        f_Interpreter = interpreter;
        f_CallableInterpreter = new(this);
        // Lexer
        f_Lexer = new(code);
        // Global
        f_Global = ScopeDef.Create(this, 
            MM_Parse(f_Lexer, f_Interpreter), 
            f_Interpreter.Callables);
        // Variables
        f_Variables = new(MM_GetStackVars(f_Global), stackSize);
        foreach (var variable in f_Interpreter.Variables)
            f_Variables.Heap.TryAdd(variable);
        // Callables
        f_Callables = new(MM_GetCallables(f_Global), stackSize);
        // Stack
        f_Stack = new(stackSize);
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

    private static readonly Value[] NO_INPUT = [];

    private static readonly ValueRef[] NO_OUTPUT = [];

    #endregion

    #region fields

    private readonly Interpreter f_Interpreter;
    private readonly CallableInterpreter f_CallableInterpreter;
    private readonly Lexer f_Lexer;
    private readonly ScopeDef f_Global;

    private readonly VariableStack f_Variables;
    private readonly CallableStack f_Callables;
    private readonly FixedStack<Scope> f_Stack;

    #endregion

    #region private methods

    /// <remarks>
    ///     Assume
    ///     <br/>- <paramref name="lexer"/> is not null
    /// </remarks>
    private static void MM_Match(Lexer lexer, TokenType type)
    {
        if (lexer.Current.Type == type) return;
        throw MM_Err_BadMatch(lexer.Current, [type]);
    }

    /// <remarks>
    ///     Assume
    ///     <br/>- <paramref name="lexer"/> is not null
    /// </remarks>
    private static void MM_Match(Lexer lexer, TokenType type0, TokenType type1)
    {
        if (lexer.Current.Type == type0) return;
        if (lexer.Current.Type == type1) return;
        throw MM_Err_BadMatch(lexer.Current, [type0, type1]);
    }

    /// <remarks>
    ///     Assume
    ///     <br/>- <paramref name="lexer"/> is not null
    /// </remarks>
    private static void MM_Match(Lexer lexer, TokenType type0, TokenType type1, TokenType type2)
    {
        if (lexer.Current.Type == type0) return;
        if (lexer.Current.Type == type1) return;
        if (lexer.Current.Type == type2) return;
        throw MM_Err_BadMatch(lexer.Current, [type0, type1, type2]);
    }

    /// <remarks>
    ///     Assume
    ///     <br/>- <paramref name="lexer"/> is not null
    /// </remarks>
    private static void MM_MatchEOLOrColon(Lexer lexer)
    {
        if (lexer.Current.IsEOLOrColon()) return;
        throw MM_Err_BadMatch(lexer.Current, [TokenType.NewLine, TokenType.Colon]);
    }

    private static List<Token> MM_CoSeIdentifiers(Lexer lexer)
    {
        List<Token> identifiers = [];
        if (lexer.Current.Type == TokenType.Identifier)
        {
            while (true)
            {
                // Get ID
                MM_Match(lexer, TokenType.Identifier);
                identifiers.Add(lexer.Current);
                lexer.Next();
                // Next
                if (lexer.Current.Type != TokenType.Comma)
                    break;
                lexer.Next();
            }
        }
        return identifiers;
    }

    /// <remarks>
    ///     Assume
    ///     <br/>- <paramref name="name"/> is not null 
    /// </remarks>
    private Variable MM_GetOrCreateVar(string name)
    {
        return f_Variables.GetOrCreate(name);
    }

    /// <remarks>
    ///     Assume
    ///     <br/>- <paramref name="global"/> is not null 
    /// </remarks>
    private static HashSet<string> MM_GetStackVars(ScopeDef global)
    {
        HashSet<string> variables = [];
        void getVariables(ScopeDef scope)
        {
            foreach (var variable in scope.VisibleVariables)
                variables.Add(variable);
            foreach (var nestedScope in scope.Nested.Values)
                getVariables(nestedScope);
        }
        try
        { getVariables(global); return variables; }
        catch when (global is null)
        { throw new ArgumentNullException(nameof(global)); }
    }

    /// <remarks>
    ///     Assume
    ///     <br/>- <paramref name="global"/> is not null 
    /// </remarks>
    private static HashSet<CallableHeader> MM_GetCallables(ScopeDef global)
    {
        HashSet<CallableHeader> headers = [];
        void getCallables(ScopeDef scope)
        {
            foreach (var callable in scope.VisibleCallables)
                headers.Add(callable.Header);
            foreach (var nestedScope in scope.Nested.Values)
                getCallables(nestedScope);
        }
        try
        { getCallables(global); return headers; }
        catch when (global is null)
        { throw new ArgumentNullException(nameof(global)); }
    }

    #endregion

    #region error
    
    /// <remarks>
    ///     Assume
    ///     <br/>- <paramref name="action"/> is not null
    /// </remarks>
    private static void MM_Run(Token token, Action action)
    {
        try
        { action(); }
        catch (BasicException e) when (e.Line <= 0)
        { throw;throw new BasicException(e.BaseMessage, token.Location); }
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

    private static BasicException MM_Err_Unexpected(Token token)
    {
        return new BasicException($"Unexpected {token.Type.UpCase()}.", token.Location);
    }

    /// <remarks>
    ///     Assume
    ///     <br/>- <paramref name="types"/> is not null
    /// </remarks>
    private static BasicException MM_Err_BadMatch(Token token, IReadOnlyCollection<TokenType> types)
    {
        if (types is null)
            return MM_Err_Unexpected(token);
        if (types.Count == 0)
            return MM_Err_Unexpected(token);
        return new(string.Format("Expected {0}; got {1}.",
            LingUtil.Connect([..types.Select(t => t.UpCase())], "or"),
            token.Type.UpCase()
            ), token.Location);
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

    #endregion

    #region extraction

    /// <remarks>
    ///     Assume
    ///     <br/>- <paramref name="lexer"/> is not null
    /// </remarks>
    private static ScopeDef1Src MM_Extract(Lexer lexer)
    {
        ExtractionContext context = new(lexer);
        context.Stack.Push(new());
        // Look thru code
        lexer.Goto(0);
        while (lexer.TryPeekNext(out _))
        {
            switch (lexer.Current.Type)
            {
                case TokenType.Def:
                    MM_Extract_Def(context);
                    break;
                case TokenType.EndDef:
                    MM_Extract_EndDef(context);
                    break;
                case TokenType.Local:
                    MM_Extract_Local(context);
                    break;
                case TokenType.If:
                    MM_Extract_If(context);
                    break;
                case TokenType.EndIf:
                    MM_Extract_EndIf(context);
                    break;
                case TokenType.Else:
                    MM_Extract_Else(context);
                    break;
                case TokenType.ElseIf:
                    MM_Extract_Else(context);
                    break;
                case TokenType.For:
                    MM_Extract_For(context);
                    break;
                case TokenType.Next:
                    MM_Extract_Next(context);
                    break;
                default:
                    context.Lexer.Next();
                    break;
            }
        }
        // Make sure were at global scope
        if (context.Stack.Count > 1)
        {
            throw new BasicException("DEF without ENDDEF.",
                context.Stack.Current!.Def);
        }
        // Make sure there are no open if/for blocks
        context.Stack.Current!.AssertExtractionStackEmpty();
        // Set entry/exit point to end of code
        context.Stack.Current!.Entry = lexer[0].Location;
        context.Stack.Current!.Exit = lexer.Current.Location;
        // Success!!!
        return context.Stack.Current!;
    }

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Extract_Def(ExtractionContext context)
    {
        var defTok = context.Lexer.Current;
        context.Lexer.Next();
        // Callable name
        MM_Match(context.Lexer, TokenType.Identifier);
        var name = context.Lexer.Current;
        context.Lexer.Next();
        // Get header
        CallableHeader header;
        ScopeDef1Src newScope = new() { Def = defTok.Location, };
        if (context.Lexer.Current.Type == TokenType.LParen)
        {
            context.Lexer.Next();
            if (context.Lexer.Current.Type == TokenType.Asterisk)
            {
                header = CallableHeader.CreateRegular(name.Operand, -1, 1);
                context.Lexer.Next();
                MM_Match(context.Lexer, TokenType.RParen);
                context.Lexer.Next();
            }
            else
            {
                var inputVars = MM_CoSeIdentifiers(context.Lexer);
                foreach (var inputVar in inputVars)
                {
                    if (newScope.LocalVars.AddInput(inputVar.Operand))
                        continue;
                    throw new BasicException(
                        "Duplicate parameter names.", 
                        inputVar.Location);
                }
                MM_Match(context.Lexer, TokenType.RParen);
                context.Lexer.Next();
                header = CallableHeader.CreateRegular(name.Operand, inputVars.Count, 1);
            }
        }
        else
        {
            // Inputs
            int inputCount;
            if (context.Lexer.Current.Type == TokenType.Asterisk)
            {
                context.Lexer.Next();
                inputCount = -1;
            }
            else
            {
                var inputVars = MM_CoSeIdentifiers(context.Lexer);
                foreach (var inputVar in inputVars)
                {
                    if (newScope.LocalVars.AddInput(inputVar.Operand))
                        continue;
                    throw new BasicException(
                        "Duplicate parameter names.", 
                        inputVar.Location);
                }
                inputCount = inputVars.Count;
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
                else
                {
                    var outputVars = MM_CoSeIdentifiers(context.Lexer);
                    foreach (var outputVar in outputVars)
                    {
                        if (newScope.LocalVars.AddOutput(outputVar.Operand))
                            continue;
                        throw new BasicException(
                            "Duplicate parameter names.", 
                            outputVar.Location);
                    }
                    outputCount = outputVars.Count;
                }
            }
            else
            {
                outputCount = 0;
            }
            header = CallableHeader.CreateRegular(name.Operand, inputCount, outputCount);
        }
        // Add to nested
        if (!context.Stack.Current!.Nested.TryAdd(header, newScope))
            throw new BasicException($"{header} already defined.", defTok.Location);
        // Push to stack
        newScope.Entry = context.Lexer.Current.Location;
        context.Stack.Push(newScope);
    }

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Extract_EndDef(ExtractionContext context)
    {
        if (context.Stack.Count == 1) throw new BasicException(
            "ENDDEF without DEF.", context.Lexer.Current.Location);
        context.Lexer.Next();
        // Make sure extraction stack is empty
        context.Stack.Current!.AssertExtractionStackEmpty();
        // Pop from stack
        context.Stack.Pop().Exit = context.Lexer.Current.Location;
    }

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Extract_Local(ExtractionContext context)
    {
        context.Lexer.Next();
        var localVars = MM_CoSeIdentifiers(context.Lexer);
        foreach (var localVar in localVars)
            context.Stack.Current!.LocalVars.Add(localVar.Operand);
    }

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Extract_If(ExtractionContext context)
    {
        context.Stack!.Current!.ExtractionStack.Push(context.Lexer.Current);
        context.Lexer.Next();
    }

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Extract_EndIf(ExtractionContext context)
    {
        if (!context.Stack.Current!.ExtractionStack.TryPop(out var exStackItem)) 
            throw new BasicException("ENDIF without IF.", context.Lexer.Current.Location);
        switch (exStackItem.Type)
        {
            case TokenType.If: break;
            case TokenType.Else: break;
            case TokenType.ElseIf: break;
            default: throw new BasicException(
                "ENDIF without IF.", context.Lexer.Current.Location);
        }
        context.Stack!.Current.Ifs.Add(exStackItem.Location, context.Lexer.Current.Location);
        context.Lexer.Next();
    }

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Extract_Else(ExtractionContext context)
    {
        if (!context.Stack.Current!.ExtractionStack.TryPop(out var exStackItem)) 
            throw new BasicException(
                $"{context.Lexer.Current.Type.UpCase()} without IF.", 
                context.Lexer.Current.Location);
        switch (exStackItem.Type)
        {
            case TokenType.If: break;
            case TokenType.ElseIf: break;
            case TokenType.Else: throw new BasicException(
                $"{context.Lexer.Current.Type.UpCase()} after ELSE.", 
                context.Lexer.Current.Location);
            default: throw new BasicException(
                $"{context.Lexer.Current.Type.UpCase()} without IF.", 
                context.Lexer.Current.Location);
        }
        context.Stack.Current.Ifs.Add(exStackItem.Location, context.Lexer.Current.Location);
        context.Stack.Current!.ExtractionStack.Push(context.Lexer.Current);
        context.Lexer.Next();
    }

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Extract_For(ExtractionContext context)
    {
        context.Stack!.Current!.ExtractionStack.Push(context.Lexer.Current);
        context.Lexer.Next();
    }

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Extract_Next(ExtractionContext context)
    {
        if (!context.Stack.Current!.ExtractionStack.TryPop(out var exStackItem)) 
            throw new BasicException("NEXT without FOR.", context.Lexer.Current.Location);
        if (exStackItem.Type != TokenType.For) 
            throw new BasicException("NEXT without FOR.", context.Lexer.Current.Location);
        // Is there a variable next to NEXT?
        context.Lexer.Next();
        if (context.Lexer.Current.Type == TokenType.Identifier)
            context.Lexer.Next();
        // Add to fors
        context.Stack!.Current.Fors.Add(exStackItem.Location, context.Lexer.Current.Location);
    }

    #endregion
    
    #region parsing

    /// <remarks>
    ///     Assume
    ///     <br/>- <paramref name="lexer"/> is not null
    ///     <br/>- <paramref name="global"/> is not null
    ///     <br/>- <paramref name="interpreter"/> is not null
    /// </remarks>
    private static ScopeDef2Src MM_Parse(Lexer lexer, Interpreter interpreter)
    {
        var global = MM_Extract(lexer);
        ParseContext context = new(lexer, global, interpreter.Callables);
        // Go thru code
        void parseThru()
        {
            // Go thru scope
            context.Lexer.Goto(context.Stack.Current!.Def1.Entry);
            while (context.Lexer.Current.Location < context.Stack.Current!.Def1.Exit)
            {
                Token keyword = context.Lexer.Current;
                // Is this empty?
                if (keyword.Type == TokenType.NewLine || keyword.Type == TokenType.Colon)
                {
                    context.Lexer.TryNext();
                    continue;
                }
                // No! Evaluate current statement.
                context.Lexer.Next();
                switch (keyword.Type)
                {
                    case TokenType.Identifier:
                        if (context.Lexer.Current.Type == TokenType.Colon)
                            MM_Parse_Label(context);
                        else
                            MM_Parse_Command(context);
                        break;
                    case TokenType.Let:
                        MM_Parse_Let(context);
                        break;
                    case TokenType.Dim:
                        MM_Parse_Dim(context);
                        break;
                    case TokenType.End:
                        break;
                    case TokenType.Goto:
                        MM_Parse_Goto(context);
                        break;
                    case TokenType.Gosub:
                        MM_Parse_Gosub(context);
                        break;
                    case TokenType.Return:
                        MM_Parse_Return(context);
                        break;
                    case TokenType.Def:
                        MM_Parse_Def(context);
                        break;
                    case TokenType.EndDef:
                        break;
                    case TokenType.Local:
                        MM_Parse_Local(context);
                        break;
                    case TokenType.If:
                        MM_Parse_If(context);
                        break;
                    case TokenType.Else:
                        MM_Parse_Else(context);
                        break;
                    case TokenType.ElseIf:
                        MM_Parse_ElseIf(context);
                        break;
                    case TokenType.EndIf:
                        MM_Parse_EndIf(context);
                        break;
                    case TokenType.For:
                        MM_Parse_For(context);
                        break;
                    case TokenType.Next:
                        MM_Parse_Next(context);
                        break;
                    case TokenType.Continue:
                        MM_Parse_Continue(context);
                        break;
                    case TokenType.Break:
                        MM_Parse_Break(context);
                        break;
                    default:
                        throw MM_Err_Unexpected(keyword);
                }
            }
            // Go thru nested scopes
            foreach (var scope in context.Stack.Current!.Nested.Values)
            {
                context.Stack.Push(scope);
                parseThru();
                context.Stack.Pop();
            }
        }
        parseThru();
        // Return global scope
        return context.Global;
    }

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static (int inputCount, int outputCount) MM_ParseArguments(
        ParseContext context, bool throwIfSpecial)
    {
        var restore = context.Lexer.Current.Location;
        (int, int) special()
        {
            context.Lexer.Goto(restore);
            return (-1, -1);
        }
        // Inputs
        int inputCount = 0;
        if (!(context.Lexer.Current.IsEOLOrColon() || 
            context.Lexer.Current.Type == TokenType.Out))
        {
            while (true)
            {
                ++inputCount;
                // Parse expression
                try
                { MM_ParseExpression(context); }
                catch when (!throwIfSpecial)
                { return special(); }
                // EOL or Out?
                if (context.Lexer.Current.IsEOLOrColon())
                    break;
                if (context.Lexer.Current.Type == TokenType.Out)
                    break;
                // Comma
                if (throwIfSpecial)
                    MM_Match(context.Lexer, TokenType.Comma);
                else if (context.Lexer.Current.Type != TokenType.Comma)
                    return special();
                context.Lexer.Next();
            }
        }
        // Outputs
        int outputCount;
        if (!context.Lexer.Current.IsEOLOrColon())
        {
            // Out keyword
            if (throwIfSpecial)
                MM_Match(context.Lexer, TokenType.Out);
            else if (context.Lexer.Current.Type != TokenType.Out)
                return special();
            context.Lexer.Next();
            // Output variables
            outputCount = MM_CoSeIdentifiers(context.Lexer).Count;
            // EOL
            if (throwIfSpecial)
                MM_MatchEOLOrColon(context.Lexer);
            else if (!context.Lexer.Current.IsEOLOrColon())
                return special();
        }
        else
        {
            outputCount = 0;
        }
        // Return
        return (inputCount, outputCount);
    }

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static int MM_ParseArguments(ParseContext context, TokenType close)
    {
        int argc = 0;
        if (context.Lexer.Current.Type != close)
        {
            while (true)
            {
                MM_ParseExpression(context);
                ++argc;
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
        return argc;
    }

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_ParseExpression(ParseContext context)
    {
        MM_ParsePrimary(context);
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
                MM_ParseArguments(context, close);
            }
            // No!
            else
            {
                // Is operator an actual operator?
                if (!PRECEDENS.TryGetValue(op.Type, out _)) break;
                // Yes! Get right-hand side
                context.Lexer.Next();
                MM_ParsePrimary(context);
            }
        }
    }

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_ParsePrimary(ParseContext context)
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
            var id = context.Lexer.Current;
            context.Lexer.Next();
            // Is this a possible function call?
            if (context.Lexer.Current.Type == TokenType.LParen)
            {
                context.Lexer.Next();
                var argc = MM_ParseArguments(context, TokenType.RParen);
                var header = CallableHeader.CreateRegular(id.Operand, argc, 1);


                if (CallableUtil.TryFind(
                    context.Stack.Current!.VisibleCallables, header, out var compatible
                    ) && (!compatible.Special))
                {
                    // Overwrite whatevers currently there (for example, call added when determining 
                    // whether or not a statement was a command or an implicit LET statement)
                    context.Stack.Current!.Calls.Remove(id.Location);
                    context.Stack.Current!.Calls.Add(id.Location, compatible);
                }
            }
        }
        // No! Is this a parenthesis block?
        else if (context.Lexer.Current.Type == TokenType.LParen)
        {
            context.Lexer.Next();
            MM_ParseExpression(context);
            MM_Match(context.Lexer, TokenType.RParen);
            context.Lexer.Next();
        }
        // No! Is this a unary operator?
        else if (context.Lexer.Current.Type == TokenType.Plus || 
            context.Lexer.Current.Type == TokenType.Minus || 
            context.Lexer.Current.Type == TokenType.Not)
        {
            context.Lexer.Next();
            MM_ParsePrimary(context);
        }
        // No!
        else
        {
            throw MM_Err_Unexpected(context.Lexer.Current);
        }
    }

    #endregion

    #region scope

    /// <remarks>
    ///     Assume
    ///     <br/>- <paramref name="def"/> is not null
    ///     <br/>- <paramref name="input"/> is not null
    ///     <br/>- <paramref name="output"/> is not null
    /// </remarks>
    private void MM_PushScope(ScopeDef def, 
        IReadOnlyList<Value> input, 
        IReadOnlyList<ValueRef> output)
    {
        // Adjust variables
        f_Variables.Push(def.VisibleVariables);
        // Adjust commands/functions
        f_Callables.Push(def.VisibleCallables);
        // Create scope
        Scope scope = new(def, input, output);
        // Push to stack
        f_Stack.Push(scope);
    }

    private Scope MM_PopScope()
    {
        Scope scope = f_Stack.Pop();
        // Adjust commands/functions
        f_Callables.Pop();
        // Adjust variables
        f_Variables.Pop();
        // Return
        return scope;
    }

    #endregion

    #region execution

    private void MM_Execute()
    {
        // Check execution stack
        try 
        { RuntimeHelpers.EnsureSufficientExecutionStack(); }
        catch
        { throw new BasicException("Out of memory.", f_Stack.Current!.Def.Def); }
        // Execute
        var @return = f_Lexer.Current.Location;
        f_Lexer.Goto(f_Stack.Current!.Def.Entry);
        while (f_Lexer.Current.Location < f_Stack.Current!.Def.Exit)
        {
            Token keyword = f_Lexer.Current;
            // Is this empty?
            if (keyword.Type == TokenType.NewLine || keyword.Type == TokenType.Colon)
            {
                f_Lexer.TryNext();
                continue;
            }
            // No! Evaluate current statement.
            f_Lexer.Next();
            switch (keyword.Type)
            {
                case TokenType.Identifier:
                    if (f_Lexer.Current.Type == TokenType.Colon)
                        MM_Exec_Label();
                    else
                        MM_Exec_Command();
                    break;
                case TokenType.Let:
                    MM_Exec_Let();
                    break;
                case TokenType.Dim:
                    MM_Exec_Dim();
                    break;
                case TokenType.End:
                    f_Lexer.Goto(f_Stack.Current!.Def.Exit);
                    break;
                case TokenType.Goto:
                    MM_Exec_Goto();
                    break;
                case TokenType.Gosub:
                    MM_Exec_Gosub();
                    break;
                case TokenType.Return:
                    MM_Exec_Return();
                    break;
                case TokenType.Def:
                    MM_Exec_Def();
                    break;
                case TokenType.EndDef:
                    break;
                case TokenType.Local:
                    MM_Exec_Local();
                    break;
                case TokenType.If:
                    MM_Exec_If();
                    break;
                case TokenType.Else:
                    MM_Exec_Else();
                    break;
                case TokenType.ElseIf:
                    MM_Exec_ElseIf();
                    break;
                case TokenType.EndIf:
                    MM_Exec_EndIf();
                    break;
                case TokenType.For:
                    MM_Exec_For();
                    break;
                case TokenType.Next:
                    MM_Exec_Next();
                    break;
                case TokenType.Continue:
                    MM_Exec_Continue();
                    break;
                case TokenType.Break:
                    MM_Exec_Break();
                    break;
                default:
                    throw MM_Err_Unexpected(keyword);
            }
        }
        // Goto return point
        f_Lexer.Goto(@return);
    }

    private (List<Value> input, List<ValueRef> output) MM_ExecArguments()
    {
        // Inputs
        List<Value> input = [];
        if (!(f_Lexer.Current.IsEOLOrColon() || f_Lexer.Current.Type == TokenType.Out))
        {
            while (true)
            {
                // Parse expression
                input.Add(MM_ExecExpression());
                // EOL or Out?
                if (f_Lexer.Current.IsEOLOrColon())
                    break;
                if (f_Lexer.Current.Type == TokenType.Out)
                    break;
                // Comma
                MM_Match(f_Lexer, TokenType.Comma);
                f_Lexer.Next();
            }
        }
        // Outputs
        List<ValueRef> output = [];
        if (!f_Lexer.Current.IsEOLOrColon())
        {
            // Out keyword
            MM_Match(f_Lexer, TokenType.Out);
            f_Lexer.Next();
            // Output variables
            output.AddRange(
                from outputName in MM_CoSeIdentifiers(f_Lexer)
                select MM_Call(outputName, () => MM_GetOrCreateVar(outputName.Operand).ValueRef));
            // EOL
            MM_MatchEOLOrColon(f_Lexer);
        }
        // Return
        return (input, output);
    }

    private List<Value> MM_ExecArguments(TokenType close)
    {
        if (f_Lexer.Current.Type != close)
        {
            List<Value> args = [];
            while (true)
            {
                args.Add(MM_ExecExpression());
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

    private ValueRef MM_ExecRefExpression()
    {
        Value array;
        // Is this an identifier?
        if (f_Lexer.Current.Type == TokenType.Identifier)
        {
            var id = f_Lexer.Current;
            // Is this a function call?
            if (f_Stack.Current!.Def.Calls.TryGetValue(f_Lexer.Current.Location, out var call))
            {
                // Skip left parenthesis
                f_Lexer.Next();
                // Gather arguments
                var args = MM_ExecArguments(TokenType.RParen);
                // Call function
                CallableActionContext context = new(f_Stack.Current!, args, [new ValueRef()]);
                MM_Run(id, () => f_Callables[call].Run(context));
                array = context.Output[0].Value;
            }
            // No!
            else
            {
                f_Lexer.Next();
                // Is this an equals sign?
                if (f_Lexer.Current.Type == TokenType.Equal)
                    return MM_GetOrCreateVar(id.Operand).ValueRef;
                // No! This better be an array.
                MM_Match(f_Lexer, TokenType.LParen, TokenType.LSqu);
                array = MM_Call(id, () => f_Variables[id.Operand].ValueRef.Value);
            }
        }
        // No! Is this parentheses?
        else if (f_Lexer.Current.Type == TokenType.LParen)
        {
            f_Lexer.Next();
            array = MM_ExecExpression();
            MM_Match(f_Lexer, TokenType.RParen);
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
            var indexes = MM_ExecArguments(close);
            // Is this an equals sign?
            if (f_Lexer.Current.Type == TokenType.Equal)
                return array.Index(indexes);
            // No!
            array = array.GetIndex(indexes);
        }
    }

    private Value MM_ExecExpression()
    {
        // Gather operations
        Value value = MM_ExecPrimary();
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
                var args = MM_ExecArguments(close);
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
            value = MM_ExecPrimary();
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

    private Value MM_ExecPrimary()
    {
        Value prim;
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
            // Is this a function call?
            if (f_Stack.Current!.Def.Calls.TryGetValue(id.Location, out var call))
            {
                // Skip left parenthesis
                f_Lexer.Next();
                // Gather arguments
                var args = MM_ExecArguments(TokenType.RParen);
                // Call function
                CallableActionContext context = new(f_Stack.Current!, args, [new ValueRef()]);
                MM_Run(id, () => f_Callables[call].Run(context));
                prim = context.Output[0].Value;
            }
            // No!
            else if (f_Variables.TryGet(id.Operand, out var primVar))
                prim = primVar.ValueRef.Value;
            else throw MM_Err_UndeclaredVar(id);
        }
        else if (f_Lexer.Current.Type == TokenType.LParen)
        {
            // '(' expr ')'
            f_Lexer.Next();
            prim = MM_ExecExpression();
            MM_Match(f_Lexer, TokenType.RParen);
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
            { prim = MM_ExecPrimary().UnaryOp(op); }
            catch (BasicException e) when (e.Line <= 0)
            { throw new BasicException(e.BaseMessage, location); }
        }
        else
        {
            throw MM_Err_Unexpected(f_Lexer.Current);
        }
        return prim;
    }

    private static bool MM_ExecEvaluateFor(Value value, Value to, Value step)
    {
        if ((bool)step.BinOp(Value.Zero, TokenType.More))
            return (bool)value.BinOp(to, TokenType.LessEqual);
        return (bool)value.BinOp(to, TokenType.MoreEqual);
    }

    private void MM_ExecCommand(CallableHeader header)
    {
        // Is this a special command?
        if (header.Special)
        {
            CallableSpecialContext context = new(f_Stack.Current!);
            f_Callables[header].Run(context);
        }
        // No!
        else
        {
            (var input, var output) = MM_ExecArguments();
            CallableActionContext context = new(f_Stack.Current!, input, output);
            f_Callables[header].Run(context);
        }
    }

    #endregion

    #region statements

    #region Let

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Parse_Let(ParseContext context)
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
            MM_ParseArguments(context, close);
        }
        context.Lexer.Next();
        // Skip over right side
        MM_ParseExpression(context);
    }

    private void MM_Exec_Let()
    {
        // Look for variable name
        var valueRef = MM_ExecRefExpression();
        // Look for equals sign
        MM_Match(f_Lexer, TokenType.Equal);
        // Determine value
        f_Lexer.Next();
        valueRef.Value = MM_ExecExpression();
    }

    #endregion

    #region Command

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Parse_Command(ParseContext context)
    {
        var id = context.Lexer.PeekPrev();
        var restore = context.Lexer.Current;
        // Is this a command or a variable?
        while (true)
        {
            // Is this an equals sign?
            if (context.Lexer.Current.Type == TokenType.Equal)
                goto let;
            // No! Is this a square bracket?
            if (context.Lexer.Current.Type == TokenType.LSqu)
                goto let;
            // No! Is this parenthesis?
            if (context.Lexer.Current.Type == TokenType.LParen)
            {
                context.Lexer.Next();
                if (MM_ParseArguments(context, TokenType.RParen) != 1)
                    goto let;
                continue;
            }
            // No!
            break;
        }
        // This is a command
        CallableHeader header;
        context.Lexer.Goto(restore.Location);
        (int inputCount, int outputCount) = MM_ParseArguments(context, false);
        if (inputCount < 0) goto special;
        header = CallableHeader.CreateRegular(id.Operand, inputCount, outputCount);
        if (CallableUtil.TryFind(
            context.Stack.Current!.VisibleCallables, header, out var compatible))
        {
            if (!compatible.Special)
            {
                context.Stack.Current!.Calls.Add(id.Location, compatible);
                return;
            }
        }
        // This is a special command
    special:
        header = CallableHeader.CreateSpecial(id.Operand);
        if (context.Specials.TryGet(header, out var special))
        {
            context.Lexer.Goto(restore.Location);
            special.Skip(context.SkipContext);
            context.Stack.Current!.Calls.Add(id.Location, header);
            return;
        }
        goto invalid;
        // This is a variable
    let:
        context.Lexer.Goto(restore.Location);
        MM_Parse_Let(context);
        return;
        // This is invalid
    invalid:
        foreach (var callable in context.Stack.Current!.VisibleCallables)
        {
            if (callable.Name != id.Operand) continue;
            throw new BasicException($"Invalid syntax for {id.Operand.UpCase()}.", id.Location);
        }
        throw new BasicException($"Unknown command: {id.Operand.UpCase()}.", id.Location);
    }

    private void MM_Exec_Command()
    {
        var id = f_Lexer.PeekPrev();
        // Is this a command call?
        if (f_Stack.Current!.Def.Calls.TryGetValue(id.Location, out var call))
        {
            MM_Run(id, () => MM_ExecCommand(call));
        }
        // No! It's an implicit LET statement.
        else
        {
            f_Lexer.Prev();
            MM_Exec_Let();
        }
    }

    #endregion

    #region Label

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Parse_Label(ParseContext context)
    {
        var id = context.Lexer.PeekPrev();
        // Is this a potential command call?
        var header = CallableHeader.CreateRegular(id.Operand, 0, 0);
        if (CallableUtil.TryFind(context.Stack.Current!.VisibleCallables!, header, out _))
        {
            MM_Parse_Command(context);
            return;
        }
        // Make sure level is 0
        if (context.Stack.Current!.BlockStack.Count > 0)
        {
            throw new BasicException(string.Format("Label declared in {0} block.",
                context.Stack.Current!.BlockStack.Current.UpCase()), 
                id.Location);
        }
        // Add label
        if (!context.Stack.Current!.Labels.TryAdd(id.Operand, context.Lexer.Current.Location))
            throw new BasicException($"{id.Operand} label already exists.", id.Location);
        // Next
        context.Lexer.Next();
    }

    private void MM_Exec_Label()
    {
        var id = f_Lexer.PeekPrev();
        // Is this a command call?
        if (f_Stack.Current!.Def.Calls.TryGetValue(id.Location, out var call))
            MM_Run(id, () => MM_ExecCommand(call));
    }

    #endregion

    #region Dim

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Parse_Dim(ParseContext context)
    {
        // Look for variable name
        MM_Match(context.Lexer, TokenType.Identifier);
        // Look for open bracket
        context.Lexer.Next();
        var close = context.Lexer.Current.Type switch
        {
            TokenType.LParen => TokenType.RParen,
            TokenType.LSqu => TokenType.RSqu,
            _ => throw MM_Err_BadMatch(context.Lexer.Current, [TokenType.LParen, TokenType.LSqu]),
        };
        // Skip over dimensions
        context.Lexer.Next();
        MM_ParseArguments(context, close);
    }

    private void MM_Exec_Dim()
    {
        // Look for variable name
        MM_Match(f_Lexer, TokenType.Identifier);
        var id = f_Lexer.Current;
        f_Lexer.Next();
        // Determine close bracket (we know this is the open bracket)
        var close = (f_Lexer.Current.Type == TokenType.LParen) ?
            TokenType.RParen : TokenType.RSqu;
        f_Lexer.Next();
        // Extract dimensions
        int[] dims = [..
            from rawDim in MM_ExecArguments(close)
            select MM_Call(id, () => {
                var v = CmdFuncUtil.ConvertToInt(rawDim);
                if (v < 0) throw new BasicException("Negative index.");
                return v; })];
        if (dims.Length > Value.MaxDims)
            throw new BasicException($"Exceeded {Value.MaxDims} dimensions.", id.Location);
        // Create array
        Value array = dims.Length switch
        {
            0 => new([]),
            1 => new(new ValueArray1(dims[0])),
            2 => new(new ValueArray2(dims[0], dims[1])),
            3 => new(new ValueArray3(dims[0], dims[1], dims[2])),
            _ => new(new ValueArray4(dims[0], dims[1], dims[2], dims[3])),
        };
        MM_GetOrCreateVar(id.Operand).ValueRef.Value = array;
    }

    #endregion

    #region Goto

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Parse_Goto(ParseContext context)
    {
        MM_Match(context.Lexer, TokenType.Identifier);
        context.Lexer.Next();
    }

    private void MM_Exec_Goto()
    {
        MM_Match(f_Lexer, TokenType.Identifier);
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
    private static void MM_Parse_Gosub(ParseContext context)
    {
        MM_Match(context.Lexer, TokenType.Identifier);
        context.Lexer.Next();
    }

    private void MM_Exec_Gosub()
    {
        MM_Match(f_Lexer, TokenType.Identifier);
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
    private static void MM_Parse_Return(ParseContext context)
    {
        if (!context.Lexer.Current.IsEOLOrColon())
            MM_ParseExpression(context);
        MM_MatchEOLOrColon(context.Lexer);
    }

    private void MM_Exec_Return()
    {
        var scope = f_Stack.Current!;
        if (scope.SubStack.Count > 0)
        {
            MM_MatchEOLOrColon(f_Lexer);
            f_Lexer.Goto(scope.SubStack.Pop());
        }
        else if (f_Stack.Count > 1)
        {
            if (scope.Output.Count > 0)
            {
                if (!f_Lexer.Current.IsEOLOrColon())
                    scope.Output[0].Value = MM_ExecExpression();
            }
            f_Lexer.Goto(scope.Def.Exit);
        }
        else
        {
            throw new BasicException(
                "Nothing to return to.", 
                f_Lexer.PeekPrev().Location);
        }
    }

    #endregion

    #region Def

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Parse_Def(ParseContext context)
    {
        var defend = context.Stack.Current!.Def1.Redirects[
            context.Lexer.PeekPrev().Location];
        context.Lexer.Goto(defend);
    }

    private void MM_Exec_Def()
    {
        f_Lexer.Goto(f_Stack!.Current!.Def.Redirects[f_Lexer.PeekPrev().Location]);
    }

    #endregion

    #region Local

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Parse_Local(ParseContext context)
    {
        MM_CoSeIdentifiers(context.Lexer);
    }

    private void MM_Exec_Local()
    {
        MM_CoSeIdentifiers(f_Lexer);
    }

    #endregion

    #region If

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Parse_If(ParseContext context)
    {
        // Push to stack
        context.Stack.Current!.BlockStack.Push(context.Lexer.PeekPrev().Type);
        // Find rest of statement
        MM_ParseExpression(context);
        MM_Match(context.Lexer, TokenType.Then);
        context.Lexer.Next();
    }

    private void MM_Exec_If()
    {
        bool conditionMet()
        {
            if ((bool)MM_ExecExpression())
            {
                // Skip THEN token (no need to check; we know it's there)
                f_Lexer.Next();
                return true;
            }
            return false;
        }
        var prev = f_Lexer.PeekPrev();
        if (!conditionMet())
        {
            while (true)
            {
                f_Lexer.Goto(f_Stack.Current!.Def.Ifs[prev.Location]);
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
    private static void MM_Parse_Else(ParseContext context)
    {
        // Update stack
        context.Stack.Current!.BlockStack.Pop();
        context.Stack.Current!.BlockStack.Push(context.Lexer.PeekPrev().Type);
    }

    private void MM_Exec_Else()
    {
        // Skip to endif
        f_Lexer.Goto(f_Stack.Current!.Def.Ifs[f_Lexer.PeekPrev().Location]);
        f_Lexer.Next();
    }

    #endregion

    #region ElseIf

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Parse_ElseIf(ParseContext context)
    {
        // Update stack
        context.Stack.Current!.BlockStack.Pop();
        context.Stack.Current!.BlockStack.Push(context.Lexer.PeekPrev().Type);
        // Find rest of statement
        MM_ParseExpression(context);
        MM_Match(context.Lexer, TokenType.Then);
        context.Lexer.Next();
    }

    private void MM_Exec_ElseIf()
    {
        var prev = f_Lexer.PeekPrev();
        // Skip to endif
        while (true)
        {
            f_Lexer.Goto(f_Stack.Current!.Def.Ifs[prev.Location]);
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
    private static void MM_Parse_EndIf(ParseContext context)
    {
        // Pop from stack
        context.Stack.Current!.BlockStack.Pop();
    }

    private void MM_Exec_EndIf() { }

    #endregion

    #region For

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Parse_For(ParseContext context)
    {
        // Push to stack
        context.Stack.Current!.BlockStack.Push(context.Lexer.PeekPrev().Type);
        // Variable
        MM_Match(context.Lexer, TokenType.Identifier);
        context.Lexer.Next();
        // Initial value
        MM_Match(context.Lexer, TokenType.Equal);
        context.Lexer.Next();
        MM_ParseExpression(context);
        // Last value
        MM_Match(context.Lexer, TokenType.To);
        context.Lexer.Next();
        MM_ParseExpression(context);
        // Is there an explicit step amount?
        if (context.Lexer.Current.Type == TokenType.Step)
        {
            context.Lexer.Next();
            MM_ParseExpression(context);
        }
    }

    private void MM_Exec_For()
    {
        var prev = f_Lexer.PeekPrev();
        var scope = f_Stack.Current!;
        try
        {
            // Determine end of block
            var blockEnd = scope.Def.Fors[prev.Location];
            // Variable
            var varName = f_Lexer.Current.Operand;
            f_Lexer.Next();
            // Initial value
            f_Lexer.Next(); // We already know equals sign is there
            var initValue = MM_ExecExpression();
            MM_GetOrCreateVar(varName).ValueRef.Value = initValue;
            // Last value
            f_Lexer.Next(); // We already know TO keyword is there
            var to = MM_ExecExpression();
            // Determine step
            Value step;
            if (f_Lexer.Current.Type == TokenType.Step)
            {
                f_Lexer.Next();
                step = MM_ExecExpression();
            }
            else
            {
                step = Value.One;
            }
            // Evaluate expression
            if (!MM_ExecEvaluateFor(initValue, to, step))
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
    private static void MM_Parse_Next(ParseContext context)
    {
        // Pop from stack
        context.Stack.Current!.BlockStack.Pop();
        // Is there a variable next to NEXT?
        if (context.Lexer.Current.Type == TokenType.Identifier)
            context.Lexer.Next();
    }

    private void MM_Exec_Next()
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
        MM_Exec_Continue();
    }

    #endregion

    #region Continue

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Parse_Continue(ParseContext context) { }

    private void MM_Exec_Continue()
    {
        var scope = f_Stack.Current!;
        if (scope.ForStack.Count == 0)
            throw MM_Err_Unexpected(f_Lexer[f_Lexer.CurrentIndex - 1]);
        var stackItem = scope.ForStack.Current!;
        try
        {
            // Increment (or decrement)
            var valueRef = f_Variables[stackItem.VarName].ValueRef;
            valueRef.Value = valueRef.Value.BinOp(stackItem.Step, TokenType.Plus);
            // Evaluate expression
            if (MM_ExecEvaluateFor(valueRef.Value, stackItem.To, stackItem.Step))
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
    private static void MM_Parse_Break(ParseContext context) { }

    private void MM_Exec_Break()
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

    /// <summary>Dumps information about the specified BASIC code</summary>
    /// <param name="interpreter">BASIC interpreter</param>
    /// <param name="code">Code to execute</param>
    /// <param name="output">Output stream</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="interpreter"/> is null
    ///     <br/>or<br/>
    ///     <paramref name="code"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     BASIC code is invalid
    /// </exception>
    public static void Dump(Interpreter interpreter, string code, TextWriter? output)
    {
        // Create context
        InterpreterContext context = new(interpreter, code, 1);
        // Dump global
        context.f_Global.Dump(output ?? interpreter.OutStream);
    }

    /// <summary>Executes the specified BASIC code</summary>
    /// <param name="interpreter">BASIC interpreter</param>
    /// <param name="code">Code to execute</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="interpreter"/> is null
    ///     <br/>or<br/>
    ///     <paramref name="code"/> is null
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    ///     <paramref name="stackSize"/> is negative or zero
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    public static void Execute(Interpreter interpreter, string code, int stackSize)
    {
        // Create context
        InterpreterContext context = new(interpreter, code, stackSize);
        // Execute
        context.MM_PushScope(context.f_Global, [], []);
        context.MM_Execute();
        context.MM_PopScope();
        // Update interpreter
        interpreter.Variables.Clear();
        foreach (var variable in context.f_Variables)
            interpreter.Variables.Add(variable);
    }

    #endregion
}