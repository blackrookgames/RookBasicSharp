using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace RookBasicSharp;

/// <summary>Represents a one-dimensional array of values</summary>
public class ValueArray1 : IValueArray, IReadOnlyList<Value>
{
    #region init

    /// <summary>Initializer for <see cref="ValueArray1"/></summary>
    /// <param name="initLength">Initial number of values in array</param>
    /// <exception cref="ArgumentOutOfRangeException">
    ///     <paramref name="initLength"/> is negative
    /// </exception>
    public ValueArray1(int initLength = 0)
    {
        if (initLength < 0)
            throw new ArgumentOutOfRangeException(
                nameof(initLength), "Length cannot be negative.");
        f_Values = [];
        f_Values.AddRange(
            from _ in Enumerable.Range(0, initLength)
            select new ValueRef());
    }

    #endregion

    #region fields

    private readonly List<ValueRef> f_Values;

    #endregion

    #region private methods

    private bool MM_IndexOOR(int index) =>
        index < 0 || index >= f_Values.Count;

    private IEnumerator<Value> MM_GetEnumerator()
    {
        foreach (var item in f_Values)
            yield return item.Value;
    }

    #endregion

    #region methods

    /// <summary>Gets a reference to the value at the specified index</summary>
    /// <param name="index">Index of value</param>
    /// <returns>Reference to value at the specified index</returns>
    /// <exception cref="IndexOutOfRangeException">
    ///     <paramref name="index"/> is out of range
    /// </exception>
    public ValueRef At(int index)
    {
        try
        { return f_Values[index]; }
        catch when (MM_IndexOOR(index))
        { throw new IndexOutOfRangeException(); }
    }

    #endregion

    #region IValueArray/IReadOnlyList

    /// <inheritdoc/>
    public int Length => f_Values.Count;

    /// <summary>Gets or sets the value at the specified index</summary>
    /// <param name="index">Index of value</param>
    /// <returns>Value at the specified index</returns>
    /// <exception cref="IndexOutOfRangeException">
    ///     <paramref name="index"/> is out of range
    /// </exception>
    public Value this[int index]
    {
        get
        {
            try
            { return f_Values[index].Value; }
            catch when (MM_IndexOOR(index))
            { throw new IndexOutOfRangeException(); }
        }
        set
        {
            try
            { f_Values[index].Value = value; }
            catch when (MM_IndexOOR(index))
            { throw new IndexOutOfRangeException(); }
        }
    }

    /// <summary>Gets an enumerator thru the array values</summary>
    /// <returns>Enumerator thru the array values</returns>
    public IEnumerator<Value> GetEnumerator() => MM_GetEnumerator();

    int IReadOnlyCollection<Value>.Count => f_Values.Count;

    IEnumerator IEnumerable.GetEnumerator() => MM_GetEnumerator();

    #endregion
}