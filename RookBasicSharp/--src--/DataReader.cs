using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace RookBasicSharp;

/// <summary>Represents a reader of embedded BASIC data</summary>
public class DataReader : IReadOnlyList<DataEntry>
{
    #region init

    /// <remarks>
    ///     Assume
    ///     <br/>- <paramref name="data"/> is not null
    /// </remarks>
    internal DataReader(IEnumerable<DataEntry> data)
    {
        f_Entries = [.. data.DistinctBy(e => e.Location).OrderBy(e => e.Location)];
        MM_SetIndex(0);
    }

    #endregion

    #region const

    private static readonly LineColumnCoord MIN_LOC = new(0, 0);
    private static readonly LineColumnCoord MAX_LOC = new(int.MaxValue, int.MaxValue);

    #endregion

    #region fields

    private readonly DataEntry[] f_Entries;
    private int f_Index;
    private DataEntry f_Entry;

    #endregion

    #region private methods

    private void MM_SetIndex(int index)
    {
        // Index
        f_Index = index;
        // Entry
        if (f_Index < 0)
            f_Entry = new(MIN_LOC, default);
        else if (f_Index >= f_Entries.Length)
            f_Entry = new(MAX_LOC, default);
        else
            f_Entry = f_Entries[f_Index];
    }

    private int MM_RestorationIndex(LineColumnCoord location) =>
        BinSearch.IndexOfOrAfter(f_Entries, location, e => e.Location);

    #endregion

    #region properties

    /// <summary>Number of data entries</summary>
    public int Length => f_Entries.Length;

    /// <summary>Current index of reader</summary>
    public int Index => f_Index;

    /// <summary>Current location of reader</summary>
    public LineColumnCoord Location => f_Entry.Location;

    #endregion

    #region private methods

    private IEnumerator<DataEntry> MM_GetEnumerator()
    {
        foreach (var entry in f_Entries)
            yield return entry;
    }

    #endregion

    #region methods

    /// <summary>Restores the reader to the specified index</summary>
    /// <param name="index">Restoration index</param>
    /// <exception cref="ArgumentOutOfRangeException">
    ///     <paramref name="index"/> is out of range
    /// </exception>
    public void Restore(int index)
    {
        if (index < 0 || index > f_Entries.Length)
            throw new ArgumentOutOfRangeException(nameof(index));
        MM_SetIndex(index);
    }

    /// <summary>Restores the reader at or at the entry following the minimum location</summary>
    /// <param name="location">Minimum location</param>
    public void Restore(LineColumnCoord location)
    {
        MM_SetIndex(MM_RestorationIndex(location));
    }

    /// <summary>Attempts to read a data value and increment the reader by one</summary>
    /// <param name="value">Read value</param>
    /// <returns>Whether or not successful</returns>
    public bool TryRead(out Value value)
    {
        if (f_Index >= 0 && f_Index < f_Entries.Length)
        {
            value = f_Entry.Value;
            MM_SetIndex(f_Index + 1);
            return true;
        }
        value = default;
        return false;
    }

    /// <summary>Reads a data value and increments the reader by one</summary>
    /// <returns>Read value</returns>
    /// <exception cref="BasicException">
    ///     Out of data
    /// </exception>
    public Value Read()
    {
        if (TryRead(out var value)) return value;
        throw new BasicException("Out of data.");
    }

    #endregion

    #region IReadOnlyList

    /// <summary>Gets the data entry at the specified index</summary>
    /// <param name="index">Index of data entry</param>
    /// <returns>Data entry at the specified index</returns>
    /// <exception cref="IndexOutOfRangeException">
    ///     <paramref name="index"/> is out of range
    /// </exception>
    public DataEntry this[int index]
    {
        get
        {
            try
            { return f_Entries[index]; }
            catch when (index < 0 || index >= f_Entries.Length)
            { throw new IndexOutOfRangeException(); }
        }
    }

    /// <summary>Gets an enumerator thru the data entries</summary>
    /// <returns>Enumerator thru the data entries</returns>
    public IEnumerator<DataEntry> GetEnumerator() => MM_GetEnumerator();

    int IReadOnlyCollection<DataEntry>.Count => f_Entries.Length;

    IEnumerator IEnumerable.GetEnumerator() => MM_GetEnumerator();

    #endregion
}