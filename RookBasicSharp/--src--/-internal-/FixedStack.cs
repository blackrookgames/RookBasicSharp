using System;
using System.Diagnostics.CodeAnalysis;

namespace RookBasicSharp;

internal class FixedStack<T>
{
    #region init

    /// <summary>Initializer for <see cref="FixedStack{T}"/></summary>
    /// <param name="capacity">Stack capacity</param>
    /// <exception cref="ArgumentOutOfRangeException">
    ///     <paramref name="capacity"/> is negative or zero
    /// </exception>
    public FixedStack(int capacity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(capacity);
        f_Items = new T[capacity];
        f_Count = 0;
        f_Current = default;
    }

    #endregion

    #region fields

    private readonly T[] f_Items;
    private int f_Count;
    private T? f_Current;

    #endregion

    #region properties

    /// <summary>Stack capacity</summary>
    public int Capacity => f_Items.Length;

    /// <summary>Number of items in stack</summary>
    public int Count => f_Count;

    /// <summary>Current item in stack</summary>
    public T? Current => f_Current;

    #endregion

    #region methods

    /// <summary>Pushes an item onto the stack</summary>
    /// <param name="item">Item to push</param>
    /// <exception cref="InvalidOperationException">
    ///     Stack overflow
    /// </exception>
    public void Push(T item)
    {
        if (f_Count == f_Items.Length)
            throw new InvalidOperationException("Stack overflow.");
        f_Items[f_Count++] = item;
        f_Current = item;
    }

    /// <summary>Attempts to pop the last item from the stack</summary>
    /// <param name="item">Popped item</param>
    /// <returns>True if successful; false if there was nothing to pop</returns>
    public bool TryPop([MaybeNullWhen(false)] out T item)
    {
        if (f_Count > 0)
        {
            item = f_Items[--f_Count];
            f_Current = (f_Count == 0) ? default : f_Items[f_Count - 1];
            return true;
        }
        item = default;
        return false;
    }

    /// <summary>Pops the last item from the stack</summary>
    /// <returns>Popped item</returns>
    /// <exception cref="InvalidOperationException">
    ///     Nothing to pop off the stack
    /// </exception>
    public T Pop()
    {
        if (TryPop(out var item)) return item;
        throw new InvalidOperationException("Nothing to pop off the stack.");
    }

    /// <summary>Clears the stack</summary>
    public void Clear()
    {
        f_Count = 0;
        f_Current = default;
    }

    #endregion
}