using System;
using System.Collections;
using System.Collections.Generic;

namespace RookBasicSharp;

/// <summary>Represents a two-dimensional array of values</summary>
public class ValueArray2 : IValueArray
{
    #region init

    /// <summary>Initializer for <see cref="ValueArray2"/></summary>
    /// <param name="dim0">Size of dimension-0</param>
    /// <param name="dim1">Size of dimension-1</param>
    /// <exception cref="ArgumentOutOfRangeException">
    ///     <paramref name="dim0"/> is negative
    ///     <br/>or<br/>
    ///     <paramref name="dim1"/> is negative
    /// </exception>
    public ValueArray2(int dim0, int dim1)
    {
        if (dim0 < 0) throw new ArgumentOutOfRangeException(
            nameof(dim0), "Dimension size cannot be negative.");
        if (dim1 < 0) throw new ArgumentOutOfRangeException(
            nameof(dim1), "Dimension size cannot be negative.");
        f_Dim0 = dim0;
        f_Dim1 = dim1;
        f_Length = f_Dim0 * f_Dim1;
        f_Values = new ValueRef[dim0, dim1];
        for (int i1 = 0; i1 < dim1; ++i1)
        {
            for (int i0 = 0; i0 < dim0; ++i0)
            {
                f_Values[i0, i1] = new();
            }
        }
    }

    #endregion

    #region fields

    private readonly ValueRef[,] f_Values;
    private readonly int f_Length;
    private readonly int f_Dim0;
    private readonly int f_Dim1;

    #endregion

    #region properties

    /// <summary>Size of dimension-0</summary>
    public int Dim0 => f_Dim0;

    /// <summary>Size of dimension-1</summary>
    public int Dim1 => f_Dim1;

    #endregion

    #region private methods

    private void MM_ThrowIfOOR(int index0, int index1)
    {
        if (index0 < 0 || index0 >= f_Dim0 || 
            index1 < 0 || index1 >= f_Dim1)
            throw new IndexOutOfRangeException();
    }

    private IEnumerator<Value> MM_GetEnumerator()
    {
        foreach (var item in f_Values)
            yield return item.Value;
    }

    #endregion

    #region methods

    /// <summary>Gets a reference to the value at the specified indexes</summary>
    /// <param name="index0">Dimension-0 index</param>
    /// <param name="index1">Dimension-1 index</param>
    /// <returns>Reference to value at the specified indexes</returns>
    /// <exception cref="IndexOutOfRangeException">
    ///     <paramref name="index0"/> is out of range
    ///     <br/>or<br/>
    ///     <paramref name="index1"/> is out of range
    /// </exception>
    public ValueRef At(int index0, int index1)
    {
        MM_ThrowIfOOR(index0, index1);
        return f_Values[index0, index1];
    }

    #endregion

    #region operators

    /// <summary>Gets or sets the value at the specified indexes</summary>
    /// <param name="index0">Dimension-0 index</param>
    /// <param name="index1">Dimension-1 index</param>
    /// <returns>Value at the specified indexes</returns>
    /// <exception cref="IndexOutOfRangeException">
    ///     <paramref name="index0"/> is out of range
    ///     <br/>or<br/>
    ///     <paramref name="index1"/> is out of range
    /// </exception>
    public Value this[int index0, int index1]
    {
        get
        {
            MM_ThrowIfOOR(index0, index1);
            return f_Values[index0, index1].Value;
        }
        set
        {
            MM_ThrowIfOOR(index0, index1);
            f_Values[index0, index1].Value = value;
        }
    }

    #endregion

    #region IValueArray

    /// <inheritdoc/>
    public int Length => f_Length;

    /// <inheritdoc/>
    public int GetDimSize(int index)
    {
        if (index < 0 || index >= 2)
            throw new ArgumentOutOfRangeException(nameof(index));
        return f_Values.GetLength(index);
    }

    /// <summary>Gets an enumerator thru the array values</summary>
    /// <returns>Enumerator thru the array values</returns>
    public IEnumerator<Value> GetEnumerator() => MM_GetEnumerator();
    
    IEnumerator IEnumerable.GetEnumerator() => MM_GetEnumerator();

    int IReadOnlyCollection<Value>.Count => f_Length;

    #endregion
}