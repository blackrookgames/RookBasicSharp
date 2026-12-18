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

    #region properties

    /// <summary>Capacity of underlying data structure</summary>
    public int Capacity => f_Values.Capacity;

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

    /// <summary>
    ///     Ensures the capacity of the underlying data 
    ///     structure is at least the specified minimum
    /// </summary>
    /// <param name="capacity">Minimum capacity</param>
    /// <returns>Adjusted capacity</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    ///     <paramref name="capacity"/> is negative
    /// </exception>
    public int EnsureCapacity(int capacity)
    {
        try
        { 
            return f_Values.EnsureCapacity(capacity);
        }
        catch when (capacity < 0)
        { 
            throw new ArgumentOutOfRangeException(nameof(capacity), 
                "Capacity cannot be negative.");
        }
    }

    /// <summary>
    ///     Trims the capacity of the underlying data structure 
    ///     so it fits the number of values in the array
    /// </summary>
    public void TrimExcess()
    {
        f_Values.TrimExcess();
    }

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

    /// <summary>Adds a value to the array</summary>
    /// <param name="value">Value to add</param>
    /// <returns>Created reference to array entry</returns>
    public ValueRef Add(Value value)
    {
        ValueRef valueRef = new();
        f_Values.Add(valueRef);
        valueRef.Value = value;
        return valueRef;
    }

    /// <summary>Inserts a value into the array</summary>
    /// <param name="index">Insertion index</param>
    /// <param name="value">Value to insert</param>
    /// <returns>Created reference to array entry</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    ///     <paramref name="index"/> is out of range
    /// </exception>
    public ValueRef Insert(int index, Value value)
    {
        if (index < 0 || index > f_Values.Count)
            throw new ArgumentOutOfRangeException(nameof(index));
        ValueRef valueRef = new();
        f_Values.Insert(index, valueRef);
        valueRef.Value = value;
        return valueRef;
    }

    /// <summary>Removes the value at the specified index</summary>
    /// <param name="index">Index of value to remove</param>
    /// <returns>Removed value</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    ///     <paramref name="index"/> is out of range
    /// </exception>
    public Value Remove(int index)
    {
        try
        {
            var value = f_Values[index].Value;
            f_Values.RemoveAt(index);
            return value;
        }
        catch when (index < 0 || index >= f_Values.Count)
        { throw new ArgumentOutOfRangeException(nameof(index)); }
    }

    /// <summary>Removes all values from the array</summary>
    public void Clear()
    {
        f_Values.Clear();
    }

    #endregion

    #region IValueArray/IReadOnlyList

    /// <inheritdoc/>
    public int Length => f_Values.Count;

    /// <inheritdoc/>
    public int GetDimSize(int index)
    {
        if (index < 0 || index >= 1)
            throw new ArgumentOutOfRangeException(nameof(index));
        return f_Values.Count;
    }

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