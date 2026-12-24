using System;

namespace RookBasicSharp;

/// <summary>Represents a BASIC data entry</summary>
/// <param name="location">Location</param>
/// <param name="value">Value</param>
public readonly struct DataEntry(LineColumnCoord location, Value value)
{
    #region properties

    /// <summary>Location</summary>
    public LineColumnCoord Location { get; } = location;

    /// <summary>Value</summary>
    public Value Value { get; } = value;

    #endregion
}

