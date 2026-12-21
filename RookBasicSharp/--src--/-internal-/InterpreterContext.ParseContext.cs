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
        ///     <br/>- <paramref name="scope"/> is not null
        ///     <br/>- <paramref name="addedCallables"/> is not null
        /// </remarks>
        private readonly struct StackItem(PreScope scope, 
            IReadOnlyList<CallableHeader> addedCallables)
        {
            public PreScope Scope { get; } = scope;
            public IReadOnlyList<CallableHeader> AddedCallables { get; } = addedCallables;
        }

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
        /// <param name="global">Global scope</param>
        /// <param name="callables">Global callables</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="lexer"/> is null
        ///     <br/>or<br/>
        ///     <paramref name="global"/> is null
        ///     <br/>or<br/>
        ///     <paramref name="callables"/> is null
        /// </exception>
        public ParseContext(Lexer lexer, PreScope global, IEnumerable<Callable> callables)
        {
            ArgumentNullException.ThrowIfNull(lexer);
            ArgumentNullException.ThrowIfNull(global);
            try
            {
                // Lexer
                f_Lexer = lexer;
                // Global
                f_Global = global;
                // Stack
                f_Stack = new();
                // Callables/Specials
                f_Callables = [];
                f_Specials = [];
                foreach (var callable in callables)
                {
                    f_Callables.Add(callable.Header);
                    if (callable.Header.Special)
                        f_Specials.TryAdd(callable);
                }
                Specials = f_Specials.AsReadOnly();
                // Redirects
                f_Redirects = new Dictionary<LineColumnCoord, LineColumnCoord>(
                    from callable in f_Global.Nested
                    select new KeyValuePair<LineColumnCoord, LineColumnCoord>(
                        callable.Value.Def, callable.Value.Exit)
                    ).ToImmutableDictionary();
                // SkipContext
                f_SkipContext = new(this);
                // Push global scope to stack
                Push(f_Global);
            }
            catch when (callables is null)
            { throw new ArgumentNullException(nameof(callables)); }
        }

        #endregion

        #region fields

        private readonly Lexer f_Lexer;
        private readonly PreScope f_Global;
        private readonly QuickStack<StackItem> f_Stack;
        private readonly HashSet<CallableHeader> f_Callables;
        private readonly CallableContext f_Specials;
        private readonly ImmutableDictionary<LineColumnCoord, LineColumnCoord> f_Redirects;
        private readonly SkipContextType f_SkipContext;

        #endregion

        #region properties

        /// <summary>Lexical analyzer</summary>
        public Lexer Lexer => f_Lexer;

        /// <summary>Global scope</summary>
        public PreScope Global => f_Global;

        /// <summary>Number of scopes in stack</summary>
        public int StackCount => f_Stack.Count;

        /// <summary>Current scope in stack</summary>
        public PreScope? StackCurrent => f_Stack.Current.Scope;

        /// <summary>Special commands</summary>
        public IReadOnlyCallableContext Specials { get; }
        
        /// <summary>Point redirects</summary>
        public ImmutableDictionary<LineColumnCoord, LineColumnCoord> Redirects => f_Redirects;

        public ICallableSkipContext SkipContext => f_SkipContext;

        #endregion

        #region methods

        /// <summary>Pushes a scope onto the stack</summary>
        /// <param name="scope">Scope to push</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="scope"/> is null
        /// </exception>
        public void Push(PreScope scope)
        {
            try
            {
                // Gather callables
                List<CallableHeader> localCallables = [..
                    from nestedScope in scope.Nested
                    where !f_Callables.Contains(nestedScope.Key)
                    select nestedScope.Key];
                // Add callables
                foreach (var callable in localCallables)
                    f_Callables.Add(callable);
                // Push
                f_Stack.Push(new(scope, localCallables));
            }
            catch when (scope is null)
            { throw new ArgumentNullException(nameof(scope)); }
        }

        /// <summary>Pops the last scope from the stack</summary>
        /// <returns>Popped scope</returns>
        /// <exception cref="InvalidOperationException">
        ///     Nothing to pop off the stack
        /// </exception>
        public PreScope Pop()
        {
            var item = f_Stack.Pop();
            // Remove added callables
            foreach (var callable in item.AddedCallables)
                f_Callables.Remove(callable);
            // Return
            return item.Scope;
        }

        /// <summary>
        ///     Attempts to find a command/function header that's compatible with the given header
        /// </summary>
        /// <param name="header">Header</param>
        /// <param name="compatible">Compatible header</param>
        /// <returns>Whether or not successful</returns>
        public bool TryFindCallable(CallableHeader header, out CallableHeader compatible)
        {
            return CallableUtil.TryFind(f_Callables, header, out compatible);
        }

        /// <summary>
        ///     Checks whether or not there's a command/function with the specified header
        /// </summary>
        /// <param name="header">Header</param>
        /// <returns>Whether or not there's a command/function with the specified header</returns>
        public bool ContainsCallable(CallableHeader header)
        {
            return f_Callables.Contains(header);
        }

        /// <summary>
        ///     Checks whether or not there are any commands/functions with the specified name
        /// </summary>
        /// <param name="name">Command/function name</param>
        /// <returns>
        ///     Whether or not there are any commands/functions with the specified name
        /// </returns>
        public bool ContainsCallable(string name)
        {
            return f_Callables.Any(c => c.Name == name);
        }

        #endregion
    }
}