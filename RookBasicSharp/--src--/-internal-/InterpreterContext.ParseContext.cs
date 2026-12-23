using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace RookBasicSharp;

internal partial class InterpreterContext
{
    private class ParseContext
    {
        #region nested

        /// <remarks>
        ///     Assume
        ///     <br/>- <paramref name="parseContext"/> is not null
        /// </remarks>
        private class SkipContextType(ParseContext parseContext) : ICallableSkipContext
        {
            private readonly ParseContext f_ParseContext = parseContext;
            public Lexer Lexer => f_ParseContext.Lexer;
            public void Match(TokenType type) => BasicException.Match(f_ParseContext.Lexer, type);
            public void SkipExpression() => f_ParseContext.ExprEval.ParseExpression();
        }

        #endregion

        #region init

        /// <summary>Initializer for <see cref="ParseContext"/></summary>
        /// <param name="lexer">Lexical analyzer</param>
        /// <param name="global">Global scope source</param>
        /// <param name="callables">Global callables</param>
        /// <param name="constants">Global constants</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="lexer"/> is null
        ///     <br/>or<br/>
        ///     <paramref name="global"/> is null
        ///     <br/>or<br/>
        ///     <paramref name="callables"/> is null
        ///     <br/>or<br/>
        ///     <paramref name="constants"/> is null
        /// </exception>
        public ParseContext(Lexer lexer, ScopeDef1Src global, 
            IEnumerable<Callable> callables, IEnumerable<Constant> constants)
        {
            ArgumentNullException.ThrowIfNull(lexer);
            ArgumentNullException.ThrowIfNull(global);
            try
            {
                // ExprEval
                f_ExprEval = new(this);
                // Lexer
                f_Lexer = lexer;
                // Global
                f_Global = new(global, [], 
                    from callable in callables select callable.Header,
                    constants);
                // Stack
                f_Stack = new();
                // Specials
                CallableCollection specials = [];
                foreach (var callable in callables)
                {
                    if (callable.Header.Special)
                        specials.TryAdd(callable);
                }
                f_Specials = specials.AsReadOnly();
                // SkipContext
                f_SkipContext = new SkipContextType(this);
                // Push global scope to stack
                f_Stack.Push(f_Global);
            }
            catch when (callables is null)
            { throw new ArgumentNullException(nameof(callables)); }
            catch when (constants is null)
            { throw new ArgumentNullException(nameof(constants)); }
        }

        #endregion

        #region fields

        private readonly ConstEvaluator f_ExprEval;
        private readonly Lexer f_Lexer;
        private readonly ScopeDef2Src f_Global;
        private readonly QuickStack<ScopeDef2Src> f_Stack;
        private readonly IROCallableCollection f_Specials;
        private readonly ICallableSkipContext f_SkipContext;

        #endregion

        #region properties

        /// <summary>Expression Evaluator</summary>
        public ConstEvaluator ExprEval => f_ExprEval;

        /// <summary>Lexical analyzer</summary>
        public Lexer Lexer => f_Lexer;

        /// <summary>Global scope</summary>
        public ScopeDef2Src Global => f_Global;

        /// <summary>Stack</summary>
        public QuickStack<ScopeDef2Src> Stack => f_Stack;

        /// <summary>Special commands</summary>
        public IROCallableCollection Specials => f_Specials;

        /// <summary>Skip context</summary>
        public ICallableSkipContext SkipContext => f_SkipContext;

        #endregion
    }
}