using System;
using System.Collections;
using System.Collections.Generic;

namespace RookBasicSharp;

/// <summary>Represents a four-dimensional array of values</summary>
public class ValueArray4 : IValueArray
{
    #region init

    /// <summary>Initializer for <see cref="ValueArray4"/></summary>
    /// <param name="dim0">Size of dimension-0</param>
    /// <param name="dim1">Size of dimension-1</param>
    /// <param name="dim2">Size of dimension-2</param>
    /// <param name="dim3">Size of dimension-3</param>
    /// <exception cref="ArgumentOutOfRangeException">
    ///     <paramref name="dim0"/> is negative
    ///     <br/>or<br/>
    ///     <paramref name="dim1"/> is negative
    ///     <br/>or<br/>
    ///     <paramref name="dim2"/> is negative
    ///     <br/>or<br/>
    ///     <paramref name="dim3"/> is negative
    /// </exception>
    public ValueArray4(int dim0, int dim1, int dim2, int dim3)
    {
        if (dim0 < 0) throw new ArgumentOutOfRangeException(
            nameof(dim0), "Dimension size cannot be negative.");
        if (dim1 < 0) throw new ArgumentOutOfRangeException(
            nameof(dim1), "Dimension size cannot be negative.");
        if (dim2 < 0) throw new ArgumentOutOfRangeException(
            nameof(dim2), "Dimension size cannot be negative.");
        if (dim3 < 0) throw new ArgumentOutOfRangeException(
            nameof(dim3), "Dimension size cannot be negative.");
        f_Dim0 = dim0;
        f_Dim1 = dim1;
        f_Dim2 = dim2;
        f_Dim3 = dim3;
        f_Length = f_Dim0 * f_Dim1 * f_Dim2 * f_Dim3;
        f_Values = new ValueRef[dim0, dim1, dim2, dim3];
        for (int i3 = 0; i3 < dim3; ++i3)
        {
            for (int i2 = 0; i2 < dim2; ++i2)
            {
                for (int i1 = 0; i1 < dim1; ++i1)
                {
                    for (int i0 = 0; i0 < dim0; ++i0)
                    {
                        f_Values[i0, i1, i2, i3] = new();
                    }
                }
            }
        }
    }

    #endregion

    #region fields

    private readonly ValueRef[,,,] f_Values;
    private readonly int f_Length;
    private readonly int f_Dim0;
    private readonly int f_Dim1;
    private readonly int f_Dim2;
    private readonly int f_Dim3;

    #endregion

    #region properties

    /// <summary>Size of dimension-0</summary>
    public int Dim0 => f_Dim0;

    /// <summary>Size of dimension-1</summary>
    public int Dim1 => f_Dim1;

    /// <summary>Size of dimension-2</summary>
    public int Dim2 => f_Dim2;

    /// <summary>Size of dimension-3</summary>
    public int Dim3 => f_Dim3;

    #endregion

    #region private methods

    private void MM_ThrowIfOOR(int index0, int index1, int index2, int index3)
    {
        if (index0 < 0 || index0 >= f_Dim0 || 
            index1 < 0 || index1 >= f_Dim1 || 
            index2 < 0 || index2 >= f_Dim2 || 
            index3 < 0 || index3 >= f_Dim3)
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
    /// <param name="index2">Dimension-2 index</param>
    /// <param name="index3">Dimension-3 index</param>
    /// <returns>Reference to value at the specified indexes</returns>
    /// <exception cref="IndexOutOfRangeException">
    ///     <paramref name="index0"/> is out of range
    ///     <br/>or<br/>
    ///     <paramref name="index1"/> is out of range
    ///     <br/>or<br/>
    ///     <paramref name="index2"/> is out of range
    ///     <br/>or<br/>
    ///     <paramref name="index3"/> is out of range
    /// </exception>
    public ValueRef At(int index0, int index1, int index2, int index3)
    {
        MM_ThrowIfOOR(index0, index1, index2, index3);
        return f_Values[index0, index1, index2, index3];
    }

    #endregion

    #region operators

    /// <summary>Gets or sets the value at the specified indexes</summary>
    /// <param name="index0">Dimension-0 index</param>
    /// <param name="index1">Dimension-1 index</param>
    /// <param name="index2">Dimension-2 index</param>
    /// <param name="index3">Dimension-3 index</param>
    /// <returns>Value at the specified indexes</returns>
    /// <exception cref="IndexOutOfRangeException">
    ///     <paramref name="index0"/> is out of range
    ///     <br/>or<br/>
    ///     <paramref name="index1"/> is out of range
    ///     <br/>or<br/>
    ///     <paramref name="index2"/> is out of range
    ///     <br/>or<br/>
    ///     <paramref name="index3"/> is out of range
    /// </exception>
    public Value this[int index0, int index1, int index2, int index3]
    {
        get
        {
            MM_ThrowIfOOR(index0, index1, index2, index3);
            return f_Values[index0, index1, index2, index3].Value;
        }
        set
        {
            MM_ThrowIfOOR(index0, index1, index2, index3);
            f_Values[index0, index1, index2, index3].Value = value;
        }
    }

    #endregion

    #region IValueArray

    /// <inheritdoc/>
    public int Length => f_Length;

    /// <inheritdoc/>
    public int GetDimSize(int index)
    {
        if (index < 0 || index >= 4)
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