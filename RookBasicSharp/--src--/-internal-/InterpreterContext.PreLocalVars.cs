using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Immutable;

namespace RookBasicSharp;

internal partial class InterpreterContext
{
    /// <summary>Represents pre-interpretation local variable data</summary>
    private class PreLocalVars : IReadOnlyCollection<string>
    {
        #region fields

        private readonly HashSet<string> f_Vars = [];
        private readonly List<string> f_Input = [];
        private readonly List<string> f_Output = [];

        #endregion

        #region properties

        /// <summary>Number of input variables</summary>
        public int InputCount => f_Input.Count;

        /// <summary>Number of output variables</summary>
        public int OutputCount => f_Output.Count;

        #endregion

        #region methods

        /// <summary>Attempts to add a variable</summary>
        /// <param name="name">Variable name</param>
        /// <returns>Whether or not successful</returns>
        public bool Add(string? name)
        {
            if (name is null) return false;
            return f_Vars.Add(name);
        }

        /// <summary>Attempts to add an input variable</summary>
        /// <param name="name">Variable name</param>
        /// <returns>Whether or not successful</returns>
        public bool AddInput(string? name)
        {
            if (name is null) return false;
            if (!f_Vars.Add(name)) return false;
            f_Input.Add(name);
            return true;
        }

        /// <summary>Attempts to add an output variable</summary>
        /// <param name="name">Variable name</param>
        /// <returns>Whether or not successful</returns>
        public bool AddOutput(string? name)
        {
            if (name is null) return false;
            if (!f_Vars.Add(name)) return false;
            f_Output.Add(name);
            return true;
        }

        /// <summary>Gets all local variables</summary>
        /// <returns>Array containing all local variables</returns>
        public ImmutableArray<string> GetVars() => [..f_Vars];

        /// <summary>Gets input variables</summary>
        /// <returns>Array containing input variables</returns>
        public ImmutableArray<string> GetInput() => [..f_Input];
        
        /// <summary>Gets output variables</summary>
        /// <returns>Array containing output variables</returns>
        public ImmutableArray<string> GetOutput() => [..f_Output];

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