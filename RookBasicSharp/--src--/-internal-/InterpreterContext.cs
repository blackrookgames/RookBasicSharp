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
        // ExprEvaluator
        f_ExprEvaluator = new(this);
    }

    #endregion

    #region const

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

    private readonly ExprEvaluator f_ExprEvaluator;

    #endregion

    #region private methods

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

    private static List<Token> MM_CoSeIdentifiers(Lexer lexer)
    {
        List<Token> identifiers = [];
        if (lexer.Current.Type == TokenType.Identifier)
        {
            while (true)
            {
                // Get ID
                BasicException.Match(lexer, TokenType.Identifier);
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
    ///     <br/>- <paramref name="args"/> is not null
    /// </remarks>
    private Value MM_CallFunction(Token token, CallableHeader header, IReadOnlyList<Value> args)
    {
        CallableActionContext context = new(f_Stack.Current!, args, [new ValueRef()]);
        BasicException.Run(token, () => f_Callables[header].Run(context));
        return context.Output[0].Value;
    }

    #endregion

    #region extraction

    private static readonly ImmutableDictionary<TokenType, Action<ExtractionContext>> EXTRACTORS = 
        new Dictionary<TokenType, Action<ExtractionContext>>() {
        { TokenType.Const, MM_Extract_Const },
        { TokenType.Def, MM_Extract_Def },
        { TokenType.EndDef, MM_Extract_EndDef },
        { TokenType.Local, MM_Extract_Local },
        { TokenType.If, MM_Extract_If },
        { TokenType.Else, MM_Extract_Else },
        { TokenType.ElseIf, MM_Extract_Else },
        { TokenType.EndIf, MM_Extract_EndIf },
        { TokenType.For, MM_Extract_For },
        { TokenType.Next, MM_Extract_Next },
        { TokenType.While, MM_Extract_While },
        { TokenType.WEnd, MM_Extract_WEnd },
    }.ToImmutableDictionary();

    /// <remarks>
    ///     Assume
    ///     <br/>- <paramref name="lexer"/> is not null
    /// </remarks>
    private static ScopeDef1Src MM_Extract(Lexer lexer)
    {
        ExtractionContext context = new(lexer);
        context.Stack.Push(new());
        // Look thru code
        context.Lexer.Goto(0);
        while (context.Lexer.TryPeekNext(out _))
        {
            if (EXTRACTORS.TryGetValue(context.Lexer.Current.Type, out var action))
                action(context);
            else
                context.Lexer.Next();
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
        context.Stack.Current!.Entry = context.Lexer[0].Location;
        context.Stack.Current!.Exit = context.Lexer.Current.Location;
        // Success!!!
        return context.Stack.Current!;
    }

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Extract_Const(ExtractionContext context)
    {
        var defTok = context.Lexer.Current;
        context.Lexer.Next();
        // Constant name
        BasicException.Match(context.Lexer, TokenType.Constant);
        var name = context.Lexer.Current.Operand[1..];
        context.Lexer.Next();
        // Add constant
        if (!context.Stack.Current!.LocalConsts.TryAdd(name, defTok.Location))
            throw new BasicException($"Constant {name} already declared.", defTok.Location);
    }

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Extract_Def(ExtractionContext context)
    {
        var defTok = context.Lexer.Current;
        context.Lexer.Next();
        // Callable name
        BasicException.Match(context.Lexer, TokenType.Identifier);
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
                BasicException.Match(context.Lexer, TokenType.RParen);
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
                BasicException.Match(context.Lexer, TokenType.RParen);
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
        BlockInfo block = new(exStackItem.Type, 
            exStackItem.Location, context.Lexer.Current.Location);
        context.Stack!.Current.Blocks.Add(block.Beg, block);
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
        BlockInfo block = new(exStackItem.Type, 
            exStackItem.Location, context.Lexer.Current.Location);
        context.Stack!.Current.Blocks.Add(block.Beg, block);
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
        // Add to blocks
        BlockInfo block = new(exStackItem.Type, 
            exStackItem.Location, context.Lexer.Current.Location);
        context.Stack!.Current.Blocks.Add(block.Beg, block);
    }

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Extract_While(ExtractionContext context)
    {
        context.Stack!.Current!.ExtractionStack.Push(context.Lexer.Current);
        context.Lexer.Next();
    }

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Extract_WEnd(ExtractionContext context)
    {
        if (!context.Stack.Current!.ExtractionStack.TryPop(out var exStackItem)) 
            throw new BasicException("WEND without WHILE.", context.Lexer.Current.Location);
        if (exStackItem.Type != TokenType.While) 
            throw new BasicException("WEND without WHILE.", context.Lexer.Current.Location);
        context.Lexer.Next();
        // Add to blocks
        BlockInfo block = new(exStackItem.Type, 
            exStackItem.Location, context.Lexer.Current.Location);
        context.Stack!.Current.Blocks.Add(block.Beg, block);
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
        ParseContext context = new(lexer, global, 
            interpreter.Callables, interpreter.Constants);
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
                if (!STATEMENTS.TryGetValue(keyword.Type, out var statementInfo))
                    throw BasicException.Unexpected(keyword);
                statementInfo.Parse(context);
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
                { context.ExprEval.ParseExpression(); }
                catch when (!throwIfSpecial)
                { return special(); }
                // EOL or Out?
                if (context.Lexer.Current.IsEOLOrColon())
                    break;
                if (context.Lexer.Current.Type == TokenType.Out)
                    break;
                // Comma
                if (throwIfSpecial)
                    BasicException.Match(context.Lexer, TokenType.Comma);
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
                BasicException.Match(context.Lexer, TokenType.Out);
            else if (context.Lexer.Current.Type != TokenType.Out)
                return special();
            context.Lexer.Next();
            // Output variables
            outputCount = MM_CoSeIdentifiers(context.Lexer).Count;
            // EOL
            if (throwIfSpecial)
                BasicException.MatchEOLOrColon(context.Lexer);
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

    private static void MM_ParsePointer(ParseContext context)
    {
        // Identifier
        BasicException.Match(context.Lexer, TokenType.Identifier);
        var id = context.Lexer.Current;
        context.Lexer.Next();
        // Check if function
        if (context.Lexer.Current.Type == TokenType.LParen)
        {
            context.Lexer.Next();
            var argc = context.ExprEval.ParseArguments(TokenType.RParen);
            var header = CallableHeader.CreateRegular(id.Operand, argc, 1);
            var scope = context.Stack.Current!;
            if (CallableUtil.TryFindFunc(scope.VisibleCallables, header, out var compatible))
            {
                // Overwrite whatevers currently there (for example, call added when determining 
                // whether or not a statement was a command or an implicit LET statement)
                scope.Calls.Remove(id.Location);
                scope.Calls.Add(id.Location, compatible);
            }
        }
        // Indexing / function arguments
        while (true)
        {
            var close = context.Lexer.Current.Type switch
            {
                TokenType.LParen => TokenType.RParen,
                TokenType.LSqu => TokenType.RSqu,
                _ => TokenType.Unknown,
            };
            if (close == TokenType.Unknown)
                break;
            context.Lexer.Next();
            context.ExprEval.ParseArguments(close);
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
            if (!STATEMENTS.TryGetValue(keyword.Type, out var statementInfo))
                throw BasicException.Unexpected(keyword);
            statementInfo.Exec(this);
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
                input.Add(f_ExprEvaluator.Expression());
                // EOL or Out?
                if (f_Lexer.Current.IsEOLOrColon())
                    break;
                if (f_Lexer.Current.Type == TokenType.Out)
                    break;
                // Comma
                BasicException.Match(f_Lexer, TokenType.Comma);
                f_Lexer.Next();
            }
        }
        // Outputs
        List<ValueRef> output = [];
        if (!f_Lexer.Current.IsEOLOrColon())
        {
            // Out keyword
            BasicException.Match(f_Lexer, TokenType.Out);
            f_Lexer.Next();
            // Output variables
            output.AddRange(
                from outputName in MM_CoSeIdentifiers(f_Lexer)
                select BasicException.Call(outputName, () => MM_GetOrCreateVar(outputName.Operand).ValueRef));
            // EOL
            BasicException.MatchEOLOrColon(f_Lexer);
        }
        // Return
        return (input, output);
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

    private ValueRef MM_ExecPointer()
    {
        // Identifier
        BasicException.Match(f_Lexer, TokenType.Identifier);
        var id = f_Lexer.Current;
        f_Lexer.Next();
        // Is this is simple variable definition?
        if (f_Lexer.Current.Type != TokenType.LParen && f_Lexer.Current.Type != TokenType.LSqu)
            return MM_GetOrCreateVar(id.Operand).ValueRef;
        // No! Check if function.
        Value array;
        if (f_Stack.Current!.Def.Calls.TryGetValue(id.Location, out var function))
        {
            // Skip parenthesis (we know it's there)
            f_Lexer.Next();
            // Gather arguments
            var args = f_ExprEvaluator.Arguments(TokenType.RParen);
            // Call function
            array = MM_CallFunction(id, function, args);
        }
        else
        {
            // Make sure this is a defined variable
            array = BasicException.Call(id, () => f_Variables[id.Operand].ValueRef.Value);
        }
        // Compute array
        while (true)
        {
            // Extract index
            var close = f_Lexer.Current.Type switch
            {
                TokenType.LParen => TokenType.RParen,
                TokenType.LSqu => TokenType.RSqu,
                _ => throw BasicException.Unexpected(f_Lexer.Current),
            };
            f_Lexer.Next();
            var indexes = f_ExprEvaluator.Arguments(close);
            // Is this another bracket?
            if (f_Lexer.Current.Type != TokenType.LParen && f_Lexer.Current.Type != TokenType.LSqu)
                return array.Index(indexes);
            // No!
            array = array.GetIndex(indexes);
        }
    }

    #endregion

    #region statements

    private static readonly ImmutableDictionary<TokenType, StatementInfo> STATEMENTS = 
        new Dictionary<TokenType, StatementInfo>() {
        { TokenType.Identifier, new(
            MM_Parse_Identifier, 
            ctx => ctx.MM_Exec_Identifier()) },
        { TokenType.Let, new(
            MM_Parse_Let, 
            ctx => ctx.MM_Exec_Let()) },
        { TokenType.Dim, new(
            MM_Parse_Dim, 
            ctx => ctx.MM_Exec_Dim()) },
        { TokenType.Const, new(
            MM_Parse_Const, 
            ctx => ctx.MM_Exec_Const()) },
        { TokenType.Data, new(
            MM_Parse_Data, 
            ctx => ctx.MM_Exec_Data()) },
        { TokenType.Restore, new(
            MM_Parse_Restore, 
            ctx => ctx.MM_Exec_Restore()) },
        { TokenType.Read, new(
            MM_Parse_Read, 
            ctx => ctx.MM_Exec_Read()) },
        { TokenType.End, new(
            MM_Parse_End, 
            ctx => ctx.MM_Exec_End()) },
        { TokenType.Goto, new(
            MM_Parse_Goto, 
            ctx => ctx.MM_Exec_Goto()) },
        { TokenType.Gosub, new(
            MM_Parse_Gosub, 
            ctx => ctx.MM_Exec_Gosub()) },
        { TokenType.Return, new(
            MM_Parse_Return, 
            ctx => ctx.MM_Exec_Return()) },
        { TokenType.Def, new(
            MM_Parse_Def, 
            ctx => ctx.MM_Exec_Def()) },
        { TokenType.EndDef, new(
            MM_Parse_EndDef, 
            ctx => ctx.MM_Exec_EndDef()) },
        { TokenType.Local, new(
            MM_Parse_Local, 
            ctx => ctx.MM_Exec_Local()) },
        { TokenType.If, new(
            MM_Parse_If, 
            ctx => ctx.MM_Exec_If()) },
        { TokenType.Else, new(
            MM_Parse_Else, 
            ctx => ctx.MM_Exec_Else()) },
        { TokenType.ElseIf, new(
            MM_Parse_ElseIf, 
            ctx => ctx.MM_Exec_ElseIf()) },
        { TokenType.EndIf, new(
            MM_Parse_EndIf, 
            ctx => ctx.MM_Exec_EndIf()) },
        { TokenType.For, new(
            MM_Parse_For, 
            ctx => ctx.MM_Exec_For()) },
        { TokenType.Next, new(
            MM_Parse_Next, 
            ctx => ctx.MM_Exec_Next()) },
        { TokenType.While, new(
            MM_Parse_While, 
            ctx => ctx.MM_Exec_While()) },
        { TokenType.WEnd, new(
            MM_Parse_WEnd, 
            ctx => ctx.MM_Exec_WEnd()) },
        { TokenType.Continue, new(
            MM_Parse_Continue, 
            ctx => ctx.MM_Exec_Continue()) },
        { TokenType.Break, new(
            MM_Parse_Break, 
            ctx => ctx.MM_Exec_Break()) },
    }.ToImmutableDictionary();

    #region Identifier

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Parse_Identifier(ParseContext context)
    {
        if (context.Lexer.Current.Type == TokenType.Colon)
            MM_Parse_Label(context);
        else
            MM_Parse_Command(context);
    }

    private void MM_Exec_Identifier()
    {
        if (f_Lexer.Current.Type == TokenType.Colon)
            MM_Exec_Label();
        else
            MM_Exec_Command();
    }

    #endregion

    #region Let

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Parse_Let(ParseContext context)
    {
        // Skip over left side
        MM_ParsePointer(context);
        BasicException.Match(context.Lexer, TokenType.Equal);
        context.Lexer.Next();
        // Skip over right side
        context.ExprEval.ParseExpression();
    }

    private void MM_Exec_Let()
    {
        // Look for variable name
        var valueRef = MM_ExecPointer();
        // Look for equals sign
        BasicException.Match(f_Lexer, TokenType.Equal);
        // Determine value
        f_Lexer.Next();
        valueRef.Value = f_ExprEvaluator.Expression();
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
                if (context.ExprEval.ParseArguments(TokenType.RParen) != 1)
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
        if (context.GlobalCallables.TryGet(header, out var special))
        {
            context.Lexer.Goto(restore.Location);
            special.Skip(context.SkipContext);
            context.Stack.Current!.Calls.Add(id.Location, header);
            return;
        }
        goto invalid;
        // This is a variable
    let:
        context.Lexer.Goto(id.Location);
        MM_Parse_Let(context);
        return;
        // This is invalid
    invalid:
        foreach (var callable in context.Stack.Current!.VisibleCallables.Keys)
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
            BasicException.Run(id, () => MM_ExecCommand(call));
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
            BasicException.Run(id, () => MM_ExecCommand(call));
    }

    #endregion

    #region Dim

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Parse_Dim(ParseContext context)
    {
        // Look for variable name
        BasicException.Match(context.Lexer, TokenType.Identifier);
        // Look for open bracket
        context.Lexer.Next();
        var close = context.Lexer.Current.Type switch
        {
            TokenType.LParen => TokenType.RParen,
            TokenType.LSqu => TokenType.RSqu,
            _ => throw BasicException.BadMatch(context.Lexer.Current, [TokenType.LParen, TokenType.LSqu]),
        };
        // Skip over dimensions
        context.Lexer.Next();
        context.ExprEval.ParseArguments(close);
    }

    private void MM_Exec_Dim()
    {
        // Look for variable name
        BasicException.Match(f_Lexer, TokenType.Identifier);
        var id = f_Lexer.Current;
        f_Lexer.Next();
        // Determine close bracket (we know this is the open bracket)
        var close = (f_Lexer.Current.Type == TokenType.LParen) ?
            TokenType.RParen : TokenType.RSqu;
        f_Lexer.Next();
        // Extract dimensions
        int[] dims = [..
            from rawDim in f_ExprEvaluator.Arguments(close)
            select BasicException.Call(id, () => {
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

    #region Const

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Parse_Const(ParseContext context)
    {
        var reFrom = context.Lexer.PeekPrev().Location;
        // Constant name; we know it's there
        var name = context.Lexer.Current.Operand[1..];
        context.Lexer.Next();
        // Equals
        BasicException.Match(context.Lexer, TokenType.Equal);
        context.Lexer.Next();
        // Value
        context.Stack!.Current!.VisibleConstants[name].Value = context.ExprEval.Expression();
        // Add to redirects
        context.Stack!.Current.ConstantRedirects.Add(reFrom, context.Lexer.Current.Location);
    }

    private void MM_Exec_Const()
    {
        f_Lexer.Goto(f_Stack!.Current!.Def.Redirects[f_Lexer.PeekPrev().Location]);
    }

    #endregion

    #region Data

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Parse_Data(ParseContext context)
    {
        var reFrom = context.Lexer.PeekPrev().Location;
        // Values
        while (!context.Lexer.Current.IsEOLOrColon()) // Trailing commas allowed
        {
            // Get data
            var dataLocation = context.Lexer.Current.Location;
            var dataValue = context.ExprEval.Expression();
            context.Stack!.Current!.DataEntries.Add(dataLocation, dataValue);
            // Is this the end?
            if (context.Lexer.Current.IsEOLOrColon())
                break;
            // No! Make sure this is a comma
            BasicException.Match(context.Lexer, TokenType.Comma);
            context.Lexer.Next();
        }
        // Add to redirects
        context.Stack.Current!.ConstantRedirects.Add(reFrom, context.Lexer.Current.Location);
    }

    private void MM_Exec_Data()
    {
        f_Lexer.Goto(f_Stack!.Current!.Def.Redirects[f_Lexer.PeekPrev().Location]);
    }

    #endregion

    #region Restore

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Parse_Restore(ParseContext context)
    {
        BasicException.Match(context.Lexer, TokenType.Identifier);
        context.Lexer.Next();
    }

    private void MM_Exec_Restore()
    {
        BasicException.Match(f_Lexer, TokenType.Identifier);
        var scope = f_Stack.Current!;
        // Locate label
        var name = f_Lexer.Current;
        if (!scope.Def.Labels.TryGet(name.Operand, out var label))
            throw new BasicException($"No label named {name.Operand}.", name.Location);
        f_Lexer.Next();
        // Restore data to label
        scope.DataReader.Restore(label.Dest);
    }

    #endregion

    #region Read

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Parse_Read(ParseContext context)
    {
        if (!context.Lexer.Current.IsEOLOrColon())
        {
            while (true)
            {
                MM_ParsePointer(context);
                // Is this the end?
                if (context.Lexer.Current.IsEOLOrColon())
                    break;
                // No! Make sure this is a comma
                BasicException.Match(context.Lexer, TokenType.Comma);
                context.Lexer.Next();
            }
        }
    }

    private void MM_Exec_Read()
    {
        var prev = f_Lexer.PeekPrev();
        if (!f_Lexer.Current.IsEOLOrColon())
        {
            while (true)
            {
                var valueRef = MM_ExecPointer();
                valueRef.Value = BasicException.Call(prev, 
                    () => f_Stack.Current!.DataReader.Read());
                // Is this the end?
                if (f_Lexer.Current.IsEOLOrColon())
                    break;
                // No! Make sure this is a comma
                BasicException.Match(f_Lexer, TokenType.Comma);
                f_Lexer.Next();
            }
        }
    }

    #endregion

    #region End

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Parse_End(ParseContext context) { }

    private void MM_Exec_End()
    {
        f_Lexer.Goto(f_Stack.Current!.Def.Exit);
    }

    #endregion

    #region Goto

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Parse_Goto(ParseContext context)
    {
        BasicException.Match(context.Lexer, TokenType.Identifier);
        context.Lexer.Next();
    }

    private void MM_Exec_Goto()
    {
        BasicException.Match(f_Lexer, TokenType.Identifier);
        var scope = f_Stack.Current!;
        // Locate label
        var name = f_Lexer.Current;
        if (!scope.Def.Labels.TryGet(name.Operand, out var label))
            throw new BasicException($"No label named {name.Operand}.", name.Location);
        // Goto label
        f_Lexer.Goto(label.Dest);
    }

    #endregion

    #region Gosub

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Parse_Gosub(ParseContext context)
    {
        BasicException.Match(context.Lexer, TokenType.Identifier);
        context.Lexer.Next();
    }

    private void MM_Exec_Gosub()
    {
        BasicException.Match(f_Lexer, TokenType.Identifier);
        var scope = f_Stack.Current!;
        // Note label name
        var name = f_Lexer.Current;
        // Note return location
        f_Lexer.Next();
        var retloc = f_Lexer.Current.Location;
        // Locate label
        if (!scope.Def.Labels.TryGet(name.Operand, out var label))
            throw new BasicException($"No label named {name.Operand}.", name.Location);
        // Push onto stack
        scope.SubStack.Push(retloc);
        // Goto label
        f_Lexer.Goto(label.Dest);
    }

    #endregion

    #region Return

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Parse_Return(ParseContext context)
    {
        if (!context.Lexer.Current.IsEOLOrColon())
            context.ExprEval.ParseExpression();
        BasicException.MatchEOLOrColon(context.Lexer);
    }

    private void MM_Exec_Return()
    {
        var scope = f_Stack.Current!;
        if (scope.SubStack.Count > 0)
        {
            BasicException.MatchEOLOrColon(f_Lexer);
            f_Lexer.Goto(scope.SubStack.Pop());
        }
        else if (f_Stack.Count > 1)
        {
            if (scope.Output.Count > 0)
            {
                if (!f_Lexer.Current.IsEOLOrColon())
                    scope.Output[0].Value = f_ExprEvaluator.Expression();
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
        var defend = context.Stack.Current!.Def1.CallableRedirects[
            context.Lexer.PeekPrev().Location];
        context.Lexer.Goto(defend);
    }

    private void MM_Exec_Def()
    {
        f_Lexer.Goto(f_Stack!.Current!.Def.Redirects[f_Lexer.PeekPrev().Location]);
    }

    #endregion

    #region EndDef

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Parse_EndDef(ParseContext context) { }

    private void MM_Exec_EndDef() { }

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
        context.ExprEval.ParseExpression();
        BasicException.Match(context.Lexer, TokenType.Then);
        context.Lexer.Next();
    }

    private void MM_Exec_If()
    {
        bool conditionMet()
        {
            if ((bool)f_ExprEvaluator.Expression())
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
                f_Lexer.Goto(f_Stack.Current!.Def.Blocks[prev.Location].End);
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
        f_Lexer.Goto(f_Stack.Current!.Def.Blocks[f_Lexer.PeekPrev().Location].End);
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
        context.ExprEval.ParseExpression();
        BasicException.Match(context.Lexer, TokenType.Then);
        context.Lexer.Next();
    }

    private void MM_Exec_ElseIf()
    {
        var prev = f_Lexer.PeekPrev();
        // Skip to endif
        while (true)
        {
            f_Lexer.Goto(f_Stack.Current!.Def.Blocks[prev.Location].End);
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
        BasicException.Match(context.Lexer, TokenType.Identifier);
        context.Lexer.Next();
        // Initial value
        BasicException.Match(context.Lexer, TokenType.Equal);
        context.Lexer.Next();
        context.ExprEval.ParseExpression();
        // Last value
        BasicException.Match(context.Lexer, TokenType.To);
        context.Lexer.Next();
        context.ExprEval.ParseExpression();
        // Is there an explicit step amount?
        if (context.Lexer.Current.Type == TokenType.Step)
        {
            context.Lexer.Next();
            context.ExprEval.ParseExpression();
        }
    }

    private void MM_Exec_For()
    {
        var prev = f_Lexer.PeekPrev();
        var scope = f_Stack.Current!;
        try
        {
            // Determine end of block
            var blockEnd = scope.Def.Blocks[prev.Location].End;
            // Variable
            var varName = f_Lexer.Current.Operand;
            f_Lexer.Next();
            // Initial value
            f_Lexer.Next(); // We already know equals sign is there
            var initValue = f_ExprEvaluator.Expression();
            MM_GetOrCreateVar(varName).ValueRef.Value = initValue;
            // Last value
            f_Lexer.Next(); // We already know TO keyword is there
            var to = f_ExprEvaluator.Expression();
            // Determine step
            Value step;
            if (f_Lexer.Current.Type == TokenType.Step)
            {
                f_Lexer.Next();
                step = f_ExprEvaluator.Expression();
            }
            else
            {
                step = Value.One;
            }
            // Evaluate expression
            if (!MM_ExecEvaluateFor(initValue, to, step))
                f_Lexer.Goto(blockEnd);
            // Push to stack
            var loopItem = LoopItem.For(f_Lexer.Current.Location, blockEnd, varName, to, step);
            scope.LoopStack.Push(loopItem);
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
        if (scope.LoopStack.Count == 0)
            throw BasicException.Unexpected(f_Lexer[f_Lexer.CurrentIndex - 1]);
        // Is there a variable specified?
        if (f_Lexer.Current.Type == TokenType.Identifier)
        {
            if (f_Lexer.Current.Operand != scope.LoopStack.Current.VarName)
            {
                throw new BasicException(string.Format(
                    "Expected the variable {0}; got {1}.",
                    scope.LoopStack.Current.VarName, f_Lexer.Current.Operand),
                    f_Lexer.Current.Location);
            }
            f_Lexer.Next();
        }
        // Continue with loop
        MM_Exec_Continue();
    }

    #endregion

    #region While

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Parse_While(ParseContext context)
    {
        // Push to stack
        context.Stack.Current!.BlockStack.Push(context.Lexer.PeekPrev().Type);
        // Expression
        context.ExprEval.ParseExpression();
    }

    private void MM_Exec_While()
    {
        var prev = f_Lexer.PeekPrev();
        var scope = f_Stack.Current!;
        // Note block beginning/end
        var blockBeg = f_Lexer.Current.Location; // After WHILE keyword
        var blockEnd = scope.Def.Blocks[prev.Location].End;
        // Test condition
        if ((bool)f_ExprEvaluator.Expression())
        {
            // Push to stack
            scope.LoopStack.Push(LoopItem.While(blockBeg, blockEnd));
        }
        else
        {
            // Skip to end
            f_Lexer.Goto(blockEnd);
        }
    }

    #endregion

    #region WEnd

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Parse_WEnd(ParseContext context) { }

    private void MM_Exec_WEnd()
    {
        MM_Exec_Continue();
    }

    #endregion

    #region Continue

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Parse_Continue(ParseContext context) { }

    private void MM_Exec_Continue()
    {
        var scope = f_Stack.Current!;
        if (scope.LoopStack.Count == 0)
            throw BasicException.Unexpected(f_Lexer[f_Lexer.CurrentIndex - 1]);
        var stackItem = scope.LoopStack.Current!;
        // Is this a FOR loop
        if (stackItem.Type == TokenType.For)
        {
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
                    scope.LoopStack.Pop();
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
        // No! Assume it's a while loop
        else
        {
            // Reevaluate expression
            f_Lexer.Goto(stackItem.BlockBeg);
            if (!(bool)f_ExprEvaluator.Expression())
            {
                // Goto end of loop
                f_Lexer.Goto(stackItem.BlockEnd);
                // Pop from stack
                scope.LoopStack.Pop();
            }
        }
    }

    #endregion

    #region Break

    /// <remarks>Assume<br/>- <paramref name="context"/> is not null</remarks>
    private static void MM_Parse_Break(ParseContext context) { }

    private void MM_Exec_Break()
    {
        var scope = f_Stack.Current!;
        if (!scope.LoopStack.TryPop(out var stackItem))
            throw BasicException.Unexpected(f_Lexer[f_Lexer.CurrentIndex - 1]);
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