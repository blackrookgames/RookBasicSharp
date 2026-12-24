using System;
using System.Collections.Generic;

namespace RookBasicSharp;

internal static class BinSearch
{
    #region private methods

    private static (int beg, int end, int index) MM_Search<TEntry, TSort>(
        IReadOnlyList<TEntry> entries, TSort target, Func<TEntry, TSort> func)
        where TSort: IComparable<TSort>
    {
        try
        {
            ArgumentNullException.ThrowIfNull(func);
            int beg = 0;
            int end = entries.Count;
            while (beg < end)
            {
                int mid = (beg + end) / 2;
                var cmp = target.CompareTo(func(entries[mid]));
                if (cmp == 0) return (beg, end, mid);
                else if (cmp < 0) end = mid;
                else beg = mid + 1;
            }
            return (beg, end, -1);
        }
        catch when (entries is null)
        { throw new ArgumentNullException(nameof(entries)); }
    }

    #endregion

    #region methods

    /// <summary>Determines the index of the target value</summary>
    /// <typeparam name="TEntry">List entry type</typeparam>
    /// <typeparam name="TSort">Sort value type</typeparam>
    /// <param name="entries">List</param>
    /// <param name="target">Target value</param>
    /// <param name="func">Retriever of sort value</param>
    /// <returns>Index of the target value (or -1 if target could not be found)</returns>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="entries"/> is null
    ///     <br/>or<br/>
    ///     <paramref name="func"/> is null
    /// </exception>
    public static int IndexOf<TEntry, TSort>(
        IReadOnlyList<TEntry> entries, TSort target, Func<TEntry, TSort> func)
        where TSort: IComparable<TSort>
    {
        try
        { return MM_Search(entries, target, func).index; }
        catch when (entries is null)
        { throw new ArgumentNullException(nameof(entries)); }
        catch when (func is null)
        { throw new ArgumentNullException(nameof(func)); }
    }

    public static int IndexOfOrBefore<TEntry, TSort>(
        IReadOnlyList<TEntry> entries, TSort target, Func<TEntry, TSort> func)
        where TSort: IComparable<TSort>
    {
        try
        {
            var (beg, end, index) = MM_Search(entries, target, func);
            return (index >= 0) ? index : (end - 1);
        }
        catch when (entries is null)
        { throw new ArgumentNullException(nameof(entries)); }
        catch when (func is null)
        { throw new ArgumentNullException(nameof(func)); }
    }

    public static int IndexOfOrAfter<TEntry, TSort>(
        IReadOnlyList<TEntry> entries, TSort target, Func<TEntry, TSort> func)
        where TSort: IComparable<TSort>
    {
        try
        {
            var (beg, end, index) = MM_Search(entries, target, func);
            return (index >= 0) ? index : beg;
        }
        catch when (entries is null)
        { throw new ArgumentNullException(nameof(entries)); }
        catch when (func is null)
        { throw new ArgumentNullException(nameof(func)); }
    }

    #endregion
}