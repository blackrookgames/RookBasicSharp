using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace RookBasicSharp;

internal partial class InterpreterContext
{
    private class CallableStack : IROCallableCollection
    {
        #region init 

        /// <summary>Initializer for <see cref="CallableStack"/></summary>
        /// <param name="headers">Callable headers</param>
        /// <param name="stackSize">Stack size</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="headers"/> is null
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="stackSize"/> is negative or zero
        /// </exception>
        public CallableStack(IEnumerable<CallableHeader> headers, int stackSize)
        {
            try
            {
                ArgumentOutOfRangeException.ThrowIfNegativeOrZero(stackSize);
                // StackSize
                f_StackSize = stackSize;
                // StackHeaders
                f_StackHeaders = [];
                foreach (var header in headers)
                    f_StackHeaders.TryAdd(header, f_StackHeaders.Count);
                // StackData
                f_StackData = new Callable?[f_StackHeaders.Count * stackSize];
                // StackLevel
                f_StackLevel = -1;
                // Total
                f_Count = 0;
            }
            catch when (headers is null)
            { throw new ArgumentNullException(nameof(headers)); }
        }

        #endregion

        #region fields

        private readonly int f_StackSize;
        private readonly Dictionary<CallableHeader, int> f_StackHeaders;
        private readonly Callable?[] f_StackData;

        private int f_StackLevel;
        private int f_Count;

        #endregion

        #region properties

        /// <summary>Number of stack levels</summary>
        public int StackSize => f_StackSize;

        /// <summary>Current stack level</summary>
        public int StackLevel => f_StackLevel;

        #endregion

        #region private methods

        private IEnumerator<Callable> MM_GetEnumerator()
        {
            if (f_StackLevel >= 0)
            {
                int offset = f_StackLevel * f_StackHeaders.Count;
                for (int length = f_StackHeaders.Count; length > 0; --length)
                {
                    var stackItem = f_StackData[offset++];
                    if (stackItem.HasValue) yield return stackItem.Value;
                }
            }
        }

        #endregion

        #region methods

        /// <summary>Pushes onto the stack</summary>
        /// <param name="visibleCallables">Visible commands/functions</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="visibleCallables"/> is null
        /// </exception>
        /// <exception cref="BasicException">
        ///     Stack overflow
        /// </exception>
        public void Push(IROCallableCollection visibleCallables)
        {
            ArgumentNullException.ThrowIfNull(visibleCallables);
            if ((f_StackLevel + 1) == f_StackSize)
                throw new BasicException("Stack overflow.");
            // Increase level
            ++f_StackLevel;
            // Setup callables
            f_Count = 0;
            int offset = f_StackLevel * f_StackHeaders.Count;
            foreach ((var header, var index) in f_StackHeaders)
            {
                if (visibleCallables.TryGet(header, out var callable))
                {
                    f_StackData[offset + index] = callable;
                    ++f_Count;
                }
                else
                {
                    f_StackData[offset + index] = null;
                }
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
            f_Count = 0;
            if (f_StackLevel >= 0)
            {
                int offset = f_StackLevel * f_StackHeaders.Count;
                foreach (var index in f_StackHeaders.Values)
                {
                    if (f_StackData[offset + index].HasValue)
                        ++f_Count;
                }
            }
        }

        #endregion

        #region IROCallableCollection

        /// <summary>Gets a visible command/function with the specified header</summary>
        /// <param name="header">Command/function header</param>
        /// <returns>Retrieved command/function</returns>
        /// <exception cref="BasicException">
        ///     Command/function named <paramref name="header"/> does not exist or is not 
        ///     currently visible
        /// </exception>
        public Callable this[CallableHeader header]
        {
            get
            {
                if (TryGet(header, out var callable)) return callable;
                throw new BasicException($"{header} does not exist.");
            }
        }

        /// <summary>Checks if there's a visible command/function with the specified header</summary>
        /// <param name="header">Command/function header</param>
        /// <returns>Whether or not the command/function exists and is visible</returns>
        public bool Exists(CallableHeader header)
        {
            return TryGet(header, out _);
        }

        /// <summary>Attempts to get a visible command/function with the specified header</summary>
        /// <param name="header">Command/function header</param>
        /// <param name="callable">Retrieved command/function</param>
        /// <returns>Whether or not the command/function exists and is visible</returns>
        public bool TryGet(CallableHeader header, [MaybeNullWhen(false)] out Callable callable)
        {
            if (f_StackLevel >= 0)
            {
                if (f_StackHeaders.TryGetValue(header, out var index))
                {
                    var stackItem = f_StackData[f_StackLevel * f_StackHeaders.Count + index];
                    if (stackItem.HasValue)
                    {
                        callable = stackItem.Value;
                        return true;
                    }
                }
            }
            callable = default;
            return false;
        }

        /// <summary>Number of commands/functions that are currently visible</summary>
        public int Count => f_Count;

        /// <summary>Gets an enumerator thru the currently visible commands/functions</summary>
        /// <returns>Enumerator thru the currently visible commands/functions</returns>
        public IEnumerator<Callable> GetEnumerator() => MM_GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => MM_GetEnumerator();

        #endregion
    }
}