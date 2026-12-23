using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

namespace RookBasicSharp;

internal partial class InterpreterContext
{
    /// <summary>Represents part 1 of a scope definition</summary>
    private class ScopeDef1
    {
        #region init
        
        /// <summary>Initializer for <see cref="ScopeDef1"/></summary>
        /// <param name="src">Source</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="src"/> is null
        /// </exception>
        public ScopeDef1(ScopeDef1Src src)
        {
            try
            {
                Def = src.Def;
                Entry = src.Entry;
                Exit = src.Exit;
                LocalVars = new(src.LocalVars);
                LocalConsts = src.LocalConsts.ToImmutableDictionary();
                Ifs = src.Ifs.ToImmutableDictionary();
                Fors = src.Fors.ToImmutableDictionary();
                CallableRedirects = new Dictionary<LineColumnCoord, LineColumnCoord>(
                    from kvp in src.Nested
                    select new KeyValuePair<LineColumnCoord, LineColumnCoord>(
                        kvp.Value.Def, kvp.Value.Exit
                    )).ToImmutableDictionary();
            }
            catch when (src is null)
            { throw new ArgumentNullException(nameof(src)); }
        }

        #endregion

        #region properties
        
        public LineColumnCoord Def { get; }
        public LineColumnCoord Entry { get; }
        public LineColumnCoord Exit { get; }
        
        public LocalVars LocalVars { get; }
        public ImmutableDictionary<CaselessString, LineColumnCoord> LocalConsts { get; }
        public ImmutableDictionary<LineColumnCoord, LineColumnCoord> Ifs { get; }
        public ImmutableDictionary<LineColumnCoord, LineColumnCoord> Fors { get; }
        public ImmutableDictionary<LineColumnCoord, LineColumnCoord> CallableRedirects { get; }

        #endregion
    }
}