namespace RookBasicSharp;

/// <summary>Represents a locator of a place in BASIC code</summary>
/// <param name="pointer">Pointer</param>
/// <param name="line">Line number</param>
/// <param name="column">Column number</param>
public struct Marker(int pointer, int line, int column)
{
    /// <summary>Pointer</summary>
    public int Pointer { get; set; } = pointer;

    /// <summary>Line number</summary>
    public int Line { get; set; } = line;

    /// <summary>Column number</summary>
    public int Column { get; set; } = column;
}
