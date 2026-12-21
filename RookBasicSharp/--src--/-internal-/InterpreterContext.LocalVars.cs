using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Immutable;

namespace RookBasicSharp;

internal partial class InterpreterContext
{
    /// <summary>Represents local variable data</summary>
    private class LocalVars : IReadOnlyCollection<string>
    {
        #region init

        /// <summary>Initializer for <see cref="LocalVars"/></summary>
        /// <param name="src">Source</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="src"/> is null
        /// </exception>
        public LocalVars(LocalVarsSrc src)
        {
            try
            {
                f_Vars = [..src];
                f_Input = src.GetInput();
                f_Output = src.GetOutput();
            }
            catch when (src is null)
            { throw new ArgumentNullException(nameof(src)); }
        }

        #endregion

        #region fields

        private readonly ImmutableHashSet<string> f_Vars = [];
        private readonly ImmutableArray<string> f_Input = [];
        private readonly ImmutableArray<string> f_Output = [];

        #endregion

        #region properties

        /// <summary>Input variables</summary>
        public ImmutableArray<string> Input => f_Input;

        /// <summary>Output variables</summary>
        public ImmutableArray<string> Output => f_Output;

        #endregion

        #region methods

        /// <summary>Checks whether or not a local variable with the specified name exists</summary>
        /// <param name="name">Variable name</param>
        /// <returns>Whether or not a local variable with the specified name exists</returns>
        public bool Exists(string? name)
        {
            if (name is null) return false;
            return f_Vars.Contains(name);
        }

        #endregion

        #region IReadOnlyCollection

        /// <summary>Total number of local variables</summary>
        public int Count => throw new NotImplementedException();

        /// <summary>Gets an enumerator thru the local variables</summary>
        /// <returns>Enumerator thru the local variables</returns>
        public IEnumerator<string> GetEnumerator() => f_Vars.GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => f_Vars.GetEnumerator();

        #endregion
    }
}