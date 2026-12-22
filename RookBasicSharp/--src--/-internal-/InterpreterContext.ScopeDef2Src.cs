using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

namespace RookBasicSharp;

internal partial class InterpreterContext
{
    /// <summary>Represents source of part 1 of a scope definition</summary>
    private class ScopeDef2Src
    {
        #region init

        /// <summary>Initializer for <see cref="ScopeDef2Src"/></summary>
        /// <param name="src">Source</param>
        /// <param name="outerVariables">Variables in outer scope</param>
        /// <param name="outerCallables">Callables in outer scope</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="src"/> is null
        ///     <br/>or<br/>
        ///     <paramref name="outerVariables"/> is null
        ///     <br/>or<br/>
        ///     <paramref name="outerCallables"/> is null
        /// </exception>
        public ScopeDef2Src(ScopeDef1Src src, 
            IEnumerable<string> outerVariables,
            IEnumerable<CallableHeader> outerCallables)
        {
            try
            {
                // Def1
                Def1 = new(src);
                // Stack
                VisibleVariables = [..outerVariables, ..Def1.LocalVars];
                VisibleCallables = [..outerCallables, .. 
                    from kvp in src.Nested
                    select kvp.Key];
                // Nested
                Nested = new Dictionary<CallableHeader, ScopeDef2Src>(
                    from kvp in src.Nested
                    select new KeyValuePair<CallableHeader, ScopeDef2Src>(
                        kvp.Key, new(kvp.Value, VisibleVariables, VisibleCallables)
                    )).AsReadOnly();
                // Labels
                Labels = [];
                // Calls
                Calls = [];
                // BlockStack
                BlockStack = new();
            }
            catch when (src is null)
            { throw new ArgumentNullException(nameof(src)); }
            catch when (outerVariables is null)
            { throw new ArgumentNullException(nameof(outerVariables)); }
            catch when (outerCallables is null)
            { throw new ArgumentNullException(nameof(outerCallables)); }
        }

        #endregion

        #region properties

        public ScopeDef1 Def1 { get; }
        public ImmutableHashSet<string> VisibleVariables { get; }
        public ImmutableHashSet<CallableHeader> VisibleCallables { get; }
        public IReadOnlyDictionary<CallableHeader, ScopeDef2Src> Nested { get; }
        public Dictionary<string, LineColumnCoord> Labels { get; }
        public Dictionary<LineColumnCoord, CallableHeader> Calls { get; }
        public QuickStack<TokenType> BlockStack { get; set; }

        #endregion
    }
}