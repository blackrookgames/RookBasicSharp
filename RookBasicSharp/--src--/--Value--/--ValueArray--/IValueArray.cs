using System;
using System.Collections.Generic;

namespace RookBasicSharp;

/// <summary>Represents an array of values</summary>
public interface IValueArray : IReadOnlyCollection<Value>
{
    /// <summary>Total number of values in the array</summary>
    public int Length { get; }
}