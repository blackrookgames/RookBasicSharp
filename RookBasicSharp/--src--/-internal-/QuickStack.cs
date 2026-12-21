using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace RookBasicSharp;

internal class QuickStack<T>
{
    #region fields

    private readonly List<T> f_Items = [];
    private T? f_Current = default;

    #endregion

    #region properties

    /// <summary>Number of items in stack</summary>
    public int Count => f_Items.Count;

    /// <summary>Current item in stack</summary>
    public T? Current => f_Current;

    #endregion

    #region methods

    /// <summary>Pushes an item onto the stack</summary>
    /// <param name="item">Item to push</param>
    public void Push(T item)
    {
        f_Items.Add(item);
        f_Current = item;
    }

    /// <summary>Attempts to pop the last item from the stack</summary>
    /// <param name="item">Popped item</param>
    /// <returns>True if successful; false if there was nothing to pop</returns>
    public bool TryPop([MaybeNullWhen(false)] out T item)
    {
        if (f_Items.Count > 0)
        {
            item = f_Items[^1];
            f_Items.RemoveAt(f_Items.Count - 1);
            f_Current = (f_Items.Count == 0) ? default : f_Items[^1];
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
        f_Items.Clear();
        f_Current = default;
    }

    #endregion
}