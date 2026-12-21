using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

namespace RookBasicSharp;

internal partial class InterpreterContext
{
    /// <summary>Represents a scope definition</summary>
    private class ScopeDef
    {
        #region properties

        /// <summary>Initializer for <see cref="ScopeDef"/></summary>
        /// <param name="src">Source</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="context"/> is null
        ///     <br/>or<br/>
        ///     <paramref name="src"/> is null
        /// </exception>
        public ScopeDef(InterpreterContext context, PreScope src)
        {
            ArgumentNullException.ThrowIfNull(context);
            try
            {
                // Context
                Context = context;
                // Def, Entry, Exit
                Def = src.Def;
                Entry = src.Entry;
                Exit = src.Exit;
                // Local Vars
                LocalVars = src.LocalVars.GetVars();
                InputVars = src.LocalVars.GetInput();
                // Ifs, Fors
                Ifs = src.Ifs.ToImmutableDictionary();
                Fors = src.Fors.ToImmutableDictionary();
                // Nested, Redirects, Callables
                Nested = new Dictionary<CallableHeader, ScopeDef>(
                    from kvp in src.Nested
                    select new KeyValuePair<CallableHeader, ScopeDef>(
                        kvp.Key, new(context, kvp.Value))
                    ).ToImmutableDictionary();
                Redirects = new Dictionary<LineColumnCoord, LineColumnCoord>(
                    from kvp in Nested
                    select new KeyValuePair<LineColumnCoord, LineColumnCoord>(
                        kvp.Value.Def, kvp.Value.Exit)
                    ).ToImmutableDictionary();
                Callables = [.. 
                    from kvp in Nested
                    select new Callable(kvp.Key, kvp.Value.MM_Run)];
                // Labels
                Labels = src.Labels.ToImmutableDictionary();
                // Calls
                Calls = src.Calls.ToImmutableDictionary();
            }
            catch when (src is null)
            { throw new ArgumentNullException(nameof(src)); }
        }

        #endregion

        #region properties

        public InterpreterContext Context { get; }
        public LineColumnCoord Def { get; }
        public LineColumnCoord Entry { get; }
        public LineColumnCoord Exit { get; }
        public ImmutableArray<string> LocalVars { get; }
        public ImmutableArray<string> InputVars { get; }
        public ImmutableDictionary<LineColumnCoord, LineColumnCoord> Ifs { get; }
        public ImmutableDictionary<LineColumnCoord, LineColumnCoord> Fors { get; }
        public ImmutableDictionary<CallableHeader, ScopeDef> Nested { get; }
        public ImmutableDictionary<LineColumnCoord, LineColumnCoord> Redirects { get; }
        public ImmutableArray<Callable> Callables { get; }
        public ImmutableDictionary<string, LineColumnCoord> Labels { get; }
        public ImmutableDictionary<LineColumnCoord, CallableHeader> Calls { get; }

        #endregion

        #region private methods

        private void MM_Run(ICallableActionContext actionContext)
        {
            ArgumentNullException.ThrowIfNull(actionContext);
            // Push to stack
            Context.MM_PushScope(this, actionContext.Output);
            // Set input
            var inputCount = Math.Min(InputVars.Length, actionContext.Input.Count);
            for (var i = 0; i < inputCount; ++i)
                Context.f_Variables[InputVars[i]].ValueRef.Value = actionContext.Input[i];
            // Execute
            Context.MM_Execute();
            // Pop from stack
            Context.MM_PopScope();
        }

        #endregion
    }
}