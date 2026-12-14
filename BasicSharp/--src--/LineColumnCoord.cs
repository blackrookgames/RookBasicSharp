namespace RookBasicSharp;

/// <summary>Represents line and column coordinates</summary>
/// <param name="line">Line number</param>
/// <param name="column">Column number</param>
public struct LineColumnCoord(int line, int column)
{
    /// <summary>Line number</summary>
    public int Line { get; set; } = line;

    /// <summary>Column number</summary>
    public int Column { get; set; } = column;
}