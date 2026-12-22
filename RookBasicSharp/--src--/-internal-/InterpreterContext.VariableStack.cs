using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;

namespace RookBasicSharp;

internal partial class InterpreterContext
{
    private class VariableStack : IROVariableCollection
    {
        #region nested

        /// <remarks>
        ///     Assume
        ///     <br/>- <paramref name="name"/> is not null
        /// </remarks>
        private class StackItem(string name)
        {
            public bool Visible { get; set; }
            public Variable Variable { get; } = new(name);
        }

        /// <remarks>
        ///     Assume
        ///     <br/>- <paramref name="stack"/> is not null
        /// </remarks>
        private class VariableHeap(VariableStack stack) : IVariableCollection
        {
            #region fields

            private readonly VariableStack f_Stack = stack;
            private readonly VariableCollection f_Variables = [];

            #endregion

            #region methods

            /// <summary>
            ///     Ensures the capacity of the underlying data structure is at the specified minimum
            /// </summary>
            /// <param name="capacity">Minimum capacity</param>
            /// <returns>Current capacity</returns>
            /// <exception cref="ArgumentOutOfRangeException">
            ///     <paramref name="capacity"/> is negative
            /// </exception>
            public int EnsureCapacity(int capacity) => f_Variables.EnsureCapacity(capacity);

            /// <summary>
            ///     Shrinks the capacity of the underlying data structure to fit the number of commands
            /// </summary>
            public void TrimExcess() => f_Variables.TrimExcess();

            #endregion

            #region IVariableCollection

            /// <inheritdoc/>
            public bool TryAdd(Variable variable)
            {
                if (f_Variables.TryAdd(variable))
                {
                    ++f_Stack.f_Count;
                    return true;
                }
                return false;
            }

            /// <inheritdoc/>
            public void Add(Variable variable)
            {
                f_Variables.Add(variable);
                ++f_Stack.f_Count;
            }

            /// <inheritdoc/>
            public bool Remove(string name)
            {
                if (f_Variables.Remove(name))
                {
                    --f_Stack.f_Count;
                    return true;
                }
                return false;
            }

            /// <inheritdoc/>
            public bool Remove(string name, [MaybeNullWhen(false)] out Variable variable)
            {
                if (f_Variables.Remove(name, out variable))
                {
                    --f_Stack.f_Count;
                    return true;
                }
                return false;
            }

            /// <inheritdoc/>
            public void Clear()
            {
                f_Stack.f_Count -= f_Variables.Count;
                f_Variables.Clear();
            }

            /// <inheritdoc/>
            public Variable this[string? name] => f_Variables[name];

            /// <inheritdoc/>
            public bool Exists(string? name) => f_Variables.Exists(name);

            /// <inheritdoc/>
            public bool TryGet(string? name, [MaybeNullWhen(false)] out Variable variable) =>
                f_Variables.TryGet(name, out variable);

            /// <summary>Number of variables</summary>
            public int Count => f_Variables.Count;

            /// <summary>Gets an enumerator thru the variables</summary>
            /// <returns>Enumerator thru the variables</returns>
            public IEnumerator<Variable> GetEnumerator() => f_Variables.GetEnumerator();

            IEnumerator IEnumerable.GetEnumerator() => f_Variables.GetEnumerator();

            #endregion
        }

        #endregion

        #region init 

        /// <summary>Initializer for <see cref="VariableStack"/></summary>
        /// <param name="stackVars">Stack variables</param>
        /// <param name="stackSize">Stack size</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="stackVars"/> is null
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="stackSize"/> is negative or zero
        /// </exception>
        public VariableStack(IEnumerable<string> stackVars, int stackSize)
        {
            try
            {
                ArgumentOutOfRangeException.ThrowIfNegativeOrZero(stackSize);
                // Heap
                f_Heap = new(this);
                // StackSize
                f_StackSize = stackSize;
                // StackVariables
                f_StackVariables = [];
                foreach (var stackVar in stackVars)
                    f_StackVariables.TryAdd(stackVar, f_StackVariables.Count);
                // StackData
                f_StackData = new StackItem[f_StackVariables.Count * stackSize];
                foreach ((var variable, var index) in f_StackVariables)
                {
                    int offset = index;
                    while (offset < f_StackData.Length)
                    {
                        f_StackData[offset] = new(variable);
                        offset += f_StackVariables.Count;
                    }
                }
                // StackLevel
                f_StackLevel = -1;
                // Total
                f_Count = 0;
            }
            catch when (stackVars is null)
            { throw new ArgumentNullException(nameof(stackVars)); }
        }

        #endregion

        #region fields

        private readonly VariableHeap f_Heap;
        private readonly int f_StackSize;
        private readonly Dictionary<string, int> f_StackVariables;
        private readonly StackItem[] f_StackData;

        private int f_StackLevel;
        private int f_Count;

        #endregion

        #region properties

        /// <summary>Variables declared in the heap</summary>
        /// <remarks>
        ///     Not all variables declared in the heap are necessarily visible to this 
        ///     object's get or enumeration methods
        /// </remarks>
        public IVariableCollection Heap => f_Heap;

        /// <summary>Number of stack levels</summary>
        public int StackSize => f_StackSize;

        /// <summary>Current stack level</summary>
        public int StackLevel => f_StackLevel;

        #endregion

        #region private methods

        private bool MM_TryGetOnStack(string? name, [MaybeNullWhen(false)] out Variable variable)
        {
            if (f_StackLevel >= 0 && name is not null)
            {
                if (f_StackVariables.TryGetValue(name, out var index))
                {
                    var stackItem = f_StackData[f_StackLevel * f_StackVariables.Count + index];
                    if (stackItem.Visible)
                    {
                        variable = stackItem.Variable;
                        return true;
                    }
                }
            }
            variable = default;
            return false;
        }

        private IEnumerator<Variable> MM_GetEnumerator()
        {
            // Loop thru stack
            if (f_StackLevel >= 0)
            {
                int offset = f_StackLevel * f_StackVariables.Count;
                for (int length = f_StackVariables.Count; length > 0; --length)
                {
                    var stackItem = f_StackData[offset++];
                    if (stackItem.Visible) yield return stackItem.Variable;
                }
            }
            // Loop thru heap
            foreach (var variable in f_Heap)
            {
                if (!MM_TryGetOnStack(variable.Name, out _))
                    yield return variable;
            }
        }

        #endregion

        #region methods

        /// <summary>Pushes onto the stack</summary>
        /// <param name="visibleVariables">Visible variables</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="visibleVariables"/> is null
        /// </exception>
        /// <exception cref="BasicException">
        ///     Stack overflow
        /// </exception>
        public void Push(ImmutableHashSet<string> visibleVariables)
        {
            ArgumentNullException.ThrowIfNull(visibleVariables);
            if ((f_StackLevel + 1) == f_StackSize)
                throw new BasicException("Stack overflow.");
            // Increase level
            ++f_StackLevel;
            // Setup variables
            f_Count = f_Heap.Count;
            int offset = f_StackLevel * f_StackVariables.Count;
            foreach ((var variable, var index) in f_StackVariables)
            {
                bool visible = visibleVariables.Contains(variable);
                f_StackData[offset + index].Visible = visible;
                if (visible) ++f_Count;
            }
        }

        /// <summary>Pops from the stack</summary>
        /// <exception cref="BasicException">
        ///     Stack underflow
        /// </exception>
        public void Pop()
        {
            if (f_StackLevel < 0)
                throw new BasicException("Stack underflow.");
            // Decrease level
            --f_StackLevel;
            // Update count
            f_Count = f_Heap.Count;
            if (f_StackLevel >= 0)
            {
                int offset = f_StackLevel * f_StackVariables.Count;
                foreach (var index in f_StackVariables.Values)
                {
                    if (f_StackData[offset + index].Visible)
                        ++f_Count;
                }
            }
        }

        /// <summary>
        ///     Gets a visible variable with the specified name, 
        ///     creating it if it doesn't exist
        /// </summary>
        /// <param name="name">Variable name</param>
        /// <returns>Variable with the specified name</returns>
        /// <exception cref="ArgumentException">
        ///     <paramref name="name"/> is null
        /// </exception>
        public Variable GetOrCreate(string name)
        {
            ArgumentNullException.ThrowIfNull(name);
            if (!TryGet(name, out var variable))
            {
                variable = new(name);
                f_Heap.Add(variable);
                ++f_Count;
            }
            return variable;
        }

        #endregion

        #region IROVariableCollection

        /// <summary>Gets a visible variable with the specified name</summary>
        /// <param name="name">Variable name</param>
        /// <returns>Retrieved variable</returns>
        /// <exception cref="BasicException">
        ///     Variable named <paramref name="name"/> does not exist or is not 
        ///     currently visible
        /// </exception>
        public Variable this[string? name]
        {
            get
            {
                if (TryGet(name, out var variable)) return variable;
                throw new BasicException($"{name} does not exist.");
            }
        }

        /// <summary>Checks if there's a visible variable with the specified name</summary>
        /// <param name="name">Variable name</param>
        /// <returns>Whether or not the variable exists and is visible</returns>
        public bool Exists(string? name)
        {
            return TryGet(name, out _);
        }

        /// <summary>Attempts to get a visible variable with the specified name</summary>
        /// <param name="name">Variable name</param>
        /// <param name="variable">Retrieved variable</param>
        /// <returns>Whether or not the variable exists and is visible</returns>
        public bool TryGet(string? name, [MaybeNullWhen(false)] out Variable variable)
        {
            if (MM_TryGetOnStack(name, out variable)) return true;
            return f_Heap.TryGet(name, out variable);
        }

        /// <summary>Number of variables that are currently visible</summary>
        public int Count => f_Count;

        /// <summary>Gets an enumerator thru the currently visible variables</summary>
        /// <returns>Enumerator thru the currently visible variables</returns>
        public IEnumerator<Variable> GetEnumerator() => MM_GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => MM_GetEnumerator();

        #endregion
    }
}