using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Linq;

namespace RookBasicSharp;

internal partial class InterpreterContext
{
    /// <summary>Represents a scope definition</summary>
    private class ScopeDef
    {
        #region init
        
        /// <summary>Initializer for <see cref="ScopeDef"/></summary>
        /// <param name="context">Interpreter context</param>
        /// <param name="src">Source</param>
        /// <param name="callables">Commands/functions</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="context"/> is null
        ///     <br/>or<br/>
        ///     <paramref name="src"/> is null
        ///     <br/>or<br/>
        ///     <paramref name="callables"/> is null
        /// </exception>
        public static ScopeDef Create(InterpreterContext context, 
            ScopeDef2Src src, IEnumerable<Callable> callables)
        {
            try
            {
                ScopeDef instance = new(context, src);
                instance.MM_SetupCallables(callables);
                return instance;
            }
            catch when (callables is null)
            { throw new ArgumentNullException(nameof(callables)); }
            catch when (context is null)
            { throw new ArgumentNullException(nameof(context)); }
            catch when (src is null)
            { throw new ArgumentNullException(nameof(src)); }
        }

#pragma warning disable CS8618
        private ScopeDef(InterpreterContext context, ScopeDef2Src src)
        {
            ArgumentNullException.ThrowIfNull(context);
            try
            {
                // Context
                Context = context;
                // Def, Entry, Exit
                Def = src.Def1.Def;
                Entry = src.Def1.Entry;
                Exit = src.Def1.Exit;
                // Local Vars
                LocalVars = src.Def1.LocalVars;
                // Blocks
                Blocks = src.Def1.Blocks;
                // Nested, Redirects
                Nested = new Dictionary<CallableHeader, ScopeDef>(
                    from kvp in src.Nested
                    select new KeyValuePair<CallableHeader, ScopeDef>(
                        kvp.Key, new(context, kvp.Value))
                    ).ToImmutableDictionary();
                Redirects = new Dictionary<LineColumnCoord, LineColumnCoord>(
                    src.Def1.CallableRedirects.Concat(src.ConstantRedirects)
                    ).ToImmutableDictionary();
                // Labels
                Labels = new(src.Labels.ToImmutableDictionary());
                // Calls
                Calls = src.Calls.ToImmutableDictionary();
                // VisibleVariables
                VisibleVariables = src.VisibleVariables;
                // VisibleCallableHeaders; Do NOT set VisibleCallables
                HashSet<CallableHeader> callableHeaders = [..src.VisibleCallables.Keys];
                f_VisibleCallableHeaders = [.. callableHeaders];
                // VisibleConstants
                ConstantCollection visibleConstants = [..
                    from kvp in src.VisibleConstants
                    select new Constant(kvp.Key, kvp.Value.Value)];
                VisibleConstants = visibleConstants.AsReadOnly();
                // DataEntries
                DataEntries = [..
                    from kvp in src.DataEntries
                    select new DataEntry(kvp.Key, kvp.Value)];
            }
            catch when (src is null)
            { throw new ArgumentNullException(nameof(src)); }
        }
#pragma warning restore CS8618

        #endregion

        #region fields

        private readonly ImmutableHashSet<CallableHeader> f_VisibleCallableHeaders;
        private IROCallableCollection f_VisibleCallables;

        #endregion

        #region properties

        public InterpreterContext Context { get; }
        public LineColumnCoord Def { get; }
        public LineColumnCoord Entry { get; }
        public LineColumnCoord Exit { get; }
        public LocalVars LocalVars { get; }
        public ImmutableDictionary<LineColumnCoord, BlockInfo> Blocks { get; }
        public ImmutableDictionary<CallableHeader, ScopeDef> Nested { get; }
        public ImmutableDictionary<LineColumnCoord, LineColumnCoord> Redirects { get; }
        public LabelCollectionWrapper Labels { get; }
        public ImmutableDictionary<LineColumnCoord, CallableHeader> Calls { get; }
        public ImmutableHashSet<string> VisibleVariables { get; }
        public IROCallableCollection VisibleCallables => f_VisibleCallables;
        public IROConstantCollection VisibleConstants { get; }
        public ImmutableArray<DataEntry> DataEntries { get; }

        #endregion

        #region private methods

        private void MM_SetupCallables(IEnumerable<Callable> outerCallables)
        {
            void assertCallablesMatch()
            {
                if (f_VisibleCallables.Count == f_VisibleCallableHeaders.Count)
                {
                    bool pass = true;
                    foreach (var header in f_VisibleCallableHeaders)
                    {
                        if (!f_VisibleCallables.Exists(header))
                        {
                            pass = false;
                            break;
                        }
                    }
                    if (pass) return;
                }
                throw new Exception(string.Format("{0} does not match {1}.",
                    nameof(f_VisibleCallables), nameof(f_VisibleCallableHeaders)));
            }
            try
            {
                try
                {
                    // Callables
                    CallableCollection callables = [];
                    foreach ((var header, var scope) in Nested)
                        callables.TryAdd(new(header, scope.MM_Run));
                    foreach (var outerCallable in outerCallables)
                        callables.TryAdd(outerCallable);
                    f_VisibleCallables = callables.AsReadOnly();
                    assertCallablesMatch();
                    // Update nested
                    foreach (var scope in Nested.Values)
                        scope.MM_SetupCallables(callables);
                }
                catch
                {
                    f_VisibleCallables = null!;
                    throw;
                }
            }
            catch when (outerCallables is null)
            { throw new ArgumentNullException(nameof(outerCallables)); }
        }

        private void MM_Run(ICallableActionContext actionContext)
        {
            ArgumentNullException.ThrowIfNull(actionContext);
            // Push to stack
            Context.MM_PushScope(this, actionContext.Input, actionContext.Output);
            // Set input
            var inputCount = Math.Min(LocalVars.Input.Length, actionContext.Input.Count);
            for (var i = 0; i < inputCount; ++i)
                Context.f_Variables[LocalVars.Input[i]].ValueRef.Value = actionContext.Input[i];
            // Execute
            Context.MM_Execute();
            // Pop from stack
            Context.MM_PopScope();
        }

        #endregion

        #region methods

        /// <summary>Dumps information about the scope</summary>
        /// <param name="output">Output stream</param>
        public void Dump(TextWriter? output)
        {
            output ??= Console.Out;
            void test(ScopeDef scopeDef, int indentAmount)
            {
                static string createIndent(int indentAmount) =>
                    new(' ', Math.Max(0, indentAmount) * 2);
                string indent = createIndent(indentAmount);
                string indent2 = createIndent(indentAmount + 1);
                // Points
                output.WriteLine($"{indent}Def: {scopeDef.Def}");
                output.WriteLine($"{indent}Entry: {scopeDef.Entry}");
                output.WriteLine($"{indent}Exit: {scopeDef.Exit}");
                // Input/output
                if (scopeDef.LocalVars.Input.Length > 0)
                {
                    var ling = LingUtil.Connect(scopeDef.LocalVars.Input, null);
                    output.WriteLine($"{indent}Input: {ling}");
                }
                if (scopeDef.LocalVars.Output.Length > 0)
                {
                    var ling = LingUtil.Connect(scopeDef.LocalVars.Output, null);
                    output.WriteLine($"{indent}Output: {ling}");
                }
                // Visible Constants
                output.WriteLine($"{indent}Visible Constants:");
                foreach (var constant in scopeDef.VisibleConstants.Select(c => c.Name).Order())
                    output.WriteLine($"{indent2}{constant}");
                // Visible Variables
                output.WriteLine($"{indent}Visible Variables:");
                foreach (var variable in scopeDef.VisibleVariables.Order())
                    output.WriteLine($"{indent2}{variable}");
                // Visible Callables
                output.WriteLine($"{indent}Visible Callables:");
                foreach (var callable in scopeDef.VisibleCallables.Select(c => c.Header).Order())
                    output.WriteLine($"{indent2}{callable}");
                // Data entries
                output.WriteLine($"{indent}Data:");
                foreach (var dataEntry in scopeDef.DataEntries)
                    output.WriteLine($"{indent2}{dataEntry.Location} {dataEntry.Value}");
                // Blocks
                if (scopeDef.Blocks.Count > 0)
                {
                    output.WriteLine($"{indent}Blocks:");
                    foreach (var item in scopeDef.Blocks.Values)
                        output.WriteLine($"{indent2}{item.Type.UpCase()} {item.Beg} {item.End}");
                }
                // Nested
                if (scopeDef.Nested.Count > 0)
                {
                    output.WriteLine($"{indent}Nested:");
                    foreach ((var header, var scope) in scopeDef.Nested)
                    {
                        output.WriteLine($"{indent2}{header}:");
                        test(scope, indentAmount: indentAmount + 2);
                    }
                }
                // Labels
                if (scopeDef.Labels.Count > 0)
                {
                    output.WriteLine($"{indent}Labels:");
                    foreach (var label in scopeDef.Labels)
                        output.WriteLine($"{indent2}{label}:");
                }
                // Calls
                if (scopeDef.Calls.Count > 0)
                {
                    output.WriteLine($"{indent}Calls:");
                    foreach (var call in scopeDef.Calls)
                        output.WriteLine($"{indent2}{call}");
                }
            }
            test(this, 0);
        }

        #endregion
    }
}