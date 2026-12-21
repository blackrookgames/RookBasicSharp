using System;
using System.Collections.Generic;
using System.Collections.Immutable;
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
            public void Match(TokenType type) => MM_Match(f_ParseContext.Lexer, type);
            public void SkipExpression() => MM_ParseExpression(f_ParseContext);
        }

        #endregion

        #region init

        /// <summary>Initializer for <see cref="ParseContext"/></summary>
        /// <param name="lexer">Lexical analyzer</param>
        /// <param name="global">Global scope source</param>
        /// <param name="callables">Global callables</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="lexer"/> is null
        ///     <br/>or<br/>
        ///     <paramref name="global"/> is null
        ///     <br/>or<br/>
        ///     <paramref name="callables"/> is null
        /// </exception>
        public ParseContext(Lexer lexer, ScopeDef1Src global, IEnumerable<Callable> callables)
        {
            ArgumentNullException.ThrowIfNull(lexer);
            ArgumentNullException.ThrowIfNull(global);
            try
            {
                // Lexer
                Lexer = lexer;
                // Global
                Global = new(global, [], 
                    from callable in callables
                    select callable.Header);
                // Stack
                Stack = new();
                // Specials
                CallableContext specials = [];
                foreach (var callable in callables)
                {
                    if (callable.Header.Special)
                        specials.TryAdd(callable);
                }
                Specials = specials.AsReadOnly();
                // SkipContext
                SkipContext = new SkipContextType(this);
                // Push global scope to stack
                Stack.Push(Global);
            }
            catch when (callables is null)
            { throw new ArgumentNullException(nameof(callables)); }
        }

        #endregion

        #region properties

        /// <summary>Lexical analyzer</summary>
        public Lexer Lexer { get; }

        /// <summary>Global scope</summary>
        public ScopeDef2Src Global { get; }

        /// <summary>Stack</summary>
        public QuickStack<ScopeDef2Src> Stack { get; }

        /// <summary>Special commands</summary>
        public IReadOnlyCallableContext Specials { get; }

        /// <summary>Skip context</summary>
        public ICallableSkipContext SkipContext { get; }

        #endregion
    }
}