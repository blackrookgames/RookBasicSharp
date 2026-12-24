using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Runtime.CompilerServices;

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
        /// <param name="outerConstants">Constants in outer scope</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="src"/> is null
        ///     <br/>or<br/>
        ///     <paramref name="outerVariables"/> is null
        ///     <br/>or<br/>
        ///     <paramref name="outerCallables"/> is null
        ///     <br/>or<br/>
        ///     <paramref name="outerConstants"/> is null
        /// </exception>
        public ScopeDef2Src(ScopeDef1Src src, 
            IEnumerable<string> outerVariables,
            IEnumerable<CallableHeader> outerCallables,
            IEnumerable<Constant> outerConstants) :
            this(src, outerVariables, 
                MM_ExtractCallables(outerCallables), 
                MM_ExtractConstants(outerConstants))
        { }

        private ScopeDef2Src(ScopeDef1Src src, 
            IEnumerable<string> outerVariables,
            IReadOnlyDictionary<CallableHeader, bool> outerCallables,
            IReadOnlyDictionary<CaselessString, ValueRef> outerConstants)
        {
            try
            {
                // Def1
                Def1 = new(src);
                // VisibleVariables
                VisibleVariables = [..outerVariables, ..Def1.LocalVars];
                // VisibleCallables
                Dictionary<CallableHeader, bool> callables = [];
                foreach (var callable in src.Nested.Keys)
                    callables.Add(callable, false); // Not global
                foreach ((var header, var isGlobal) in outerCallables)
                    callables.TryAdd(header, isGlobal);
                VisibleCallables = callables.AsReadOnly();
                // VisibleConstants
                Dictionary<CaselessString, ValueRef> constants = [];
                foreach (var constant in src.LocalConsts.Keys)
                    constants.Add(constant, new());
                foreach ((var name, var value) in outerConstants)
                    constants.TryAdd(name, value);
                VisibleConstants = constants.AsReadOnly();
                // Labels
                Labels = [];
                // Calls
                Calls = [];
                // ConstantRedirects
                ConstantRedirects = [];
                // DataEntries
                DataEntries = [];
                // Nested
                Nested = new Dictionary<CallableHeader, ScopeDef2Src>(
                    from kvp in src.Nested
                    let newScope = new ScopeDef2Src(
                        kvp.Value, VisibleVariables, VisibleCallables, VisibleConstants)
                    select new KeyValuePair<CallableHeader, ScopeDef2Src>(
                        kvp.Key, newScope)
                    ).AsReadOnly();
                // BlockStack
                BlockStack = new();
            }
            catch when (src is null)
            { throw new ArgumentNullException(nameof(src)); }
            catch when (outerVariables is null)
            { throw new ArgumentNullException(nameof(outerVariables)); }
            catch when (outerCallables is null)
            { throw new ArgumentNullException(nameof(outerCallables)); }
            catch when (outerConstants is null)
            { throw new ArgumentNullException(nameof(outerConstants)); }
        }

        #endregion

        #region properties

        public ScopeDef1 Def1 { get; }
        public ImmutableHashSet<string> VisibleVariables { get; }
        public IReadOnlyDictionary<CallableHeader, bool> VisibleCallables { get; }
        public IReadOnlyDictionary<CaselessString, ValueRef> VisibleConstants { get; }
        public Dictionary<string, LineColumnCoord> Labels { get; }
        public Dictionary<LineColumnCoord, CallableHeader> Calls { get; }
        public Dictionary<LineColumnCoord, LineColumnCoord> ConstantRedirects { get; }
        public Dictionary<LineColumnCoord, Value> DataEntries { get; }
        public IReadOnlyDictionary<CallableHeader, ScopeDef2Src> Nested { get; }
        public QuickStack<TokenType> BlockStack { get; set; }
        
        #endregion

        #region private methods

        private static Dictionary<CallableHeader, bool> MM_ExtractCallables(
            IEnumerable<CallableHeader> callables,
            [CallerArgumentExpression(nameof(callables))] string? callablesParam = null)
        {
            try
            {
                Dictionary<CallableHeader, bool> dict = [];
                foreach (var callable in callables)
                    dict.TryAdd(callable, true); // Assume callable is global
                return dict;
            }
            catch when (callables is null)
            { throw new ArgumentNullException(callablesParam); }
        }

        private static Dictionary<CaselessString, ValueRef> MM_ExtractConstants(
            IEnumerable<Constant> constants,
            [CallerArgumentExpression(nameof(constants))] string? constantsParam = null)
        {
            try
            {
                Dictionary<CaselessString, ValueRef> dict = [];
                foreach (var constant in constants)
                    dict.TryAdd(constant.Name, new() { Value = constant.Value, });
                return dict;
            }
            catch when (constants is null)
            { throw new ArgumentNullException(constantsParam); }
        }

        #endregion
    }
}