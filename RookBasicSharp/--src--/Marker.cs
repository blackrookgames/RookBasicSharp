namespace RookBasicSharp;

/// <summary>Represents a locator of a place in BASIC code</summary>
/// <param name="pointer">Pointer</param>
/// <param name="curr">Current line/column coordinates</param>
/// <param name="prev">Previous line/column coordinates</param>
public struct Marker(int pointer, LineColumnCoord curr, LineColumnCoord prev)
{
    /// <summary>Pointer</summary>
    public int Pointer { get; set; } = pointer;

    /// <summary>Current line/column coordinates</summary>
    public LineColumnCoord Curr { get; set; } = curr;

    /// <summary>Previous line/column coordinates</summary>
    public LineColumnCoord Prev { get; set; } = prev;
}
