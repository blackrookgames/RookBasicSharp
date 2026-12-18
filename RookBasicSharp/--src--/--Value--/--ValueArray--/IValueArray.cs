using System;
using System.Collections.Generic;

namespace RookBasicSharp;

/// <summary>Represents an array of values</summary>
public interface IValueArray : IReadOnlyCollection<Value>
{
    /// <summary>Total number of values in the array</summary>
    public int Length { get; }

    /// <summary>Gets the size of the specified dimension</summary>
    /// <param name="index">Dimension index</param>
    /// <returns>Size of the specified dimension</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    ///     <paramref name="index"/> is out of range
    /// </exception>
    public int GetDimSize(int index);
}