using System;

namespace RookBasicSharp;

/// <summary>Represents line and column coordinates</summary>
/// <param name="line">Line number</param>
/// <param name="column">Column number</param>
public struct LineColumnCoord(int line, int column) : IEquatable<LineColumnCoord>, IComparable<LineColumnCoord>
{
    #region properties

    /// <summary>Line number</summary>
    public int Line { get; set; } = line;

    /// <summary>Column number</summary>
    public int Column { get; set; } = column;

    #endregion

    #region private methods

    private readonly bool MM_Equals(LineColumnCoord other) =>
        Line == other.Line && Column == other.Column;

    #endregion

    #region operators

    /// <summary>Equal-to operator</summary>
    /// <param name="a">Value A</param>
    /// <param name="b">Value B</param>
    /// <returns>Result</returns>
    public static bool operator ==(LineColumnCoord a, LineColumnCoord b) =>
        a.MM_Equals(b);
        
    /// <summary>Not-equal-to operator</summary>
    /// <param name="a">Value A</param>
    /// <param name="b">Value B</param>
    /// <returns>Result</returns>
    public static bool operator !=(LineColumnCoord a, LineColumnCoord b) =>
        !a.MM_Equals(b);
        
    /// <summary>Less-than operator</summary>
    /// <param name="a">Value A</param>
    /// <param name="b">Value B</param>
    /// <returns>Result</returns>
    public static bool operator <(LineColumnCoord a, LineColumnCoord b) =>
        a.CompareTo(b) < 0;
        
    /// <summary>Greater-than operator</summary>
    /// <param name="a">Value A</param>
    /// <param name="b">Value B</param>
    /// <returns>Result</returns>
    public static bool operator >(LineColumnCoord a, LineColumnCoord b) =>
        a.CompareTo(b) > 0;

    /// <summary>Less-than-or-equal-to operator</summary>
    /// <param name="a">Value A</param>
    /// <param name="b">Value B</param>
    /// <returns>Result</returns>
    public static bool operator <=(LineColumnCoord a, LineColumnCoord b) =>
        a.CompareTo(b) <= 0;

    /// <summary>Greater-than-or-equal-to operator</summary>
    /// <param name="a">Value A</param>
    /// <param name="b">Value B</param>
    /// <returns>Result</returns>
    public static bool operator >=(LineColumnCoord a, LineColumnCoord b) =>
        a.CompareTo(b) >= 0;

    #endregion

    #region object

    /// <summary>Creates a string representation of the <see cref="LineColumnCoord"/></summary>
    /// <returns>String representation of the <see cref="LineColumnCoord"/></returns>
    public readonly override string ToString() => $"Line {Line} Column {Column}";

    /// <summary>
    ///     Checks if the specified object is a <see cref="LineColumnCoord"/> 
    ///     and equal to the current <see cref="LineColumnCoord"/>
    /// </summary>
    /// <param name="obj">Object to check</param>
    /// <returns>
    ///     True if the specified object is a <see cref="LineColumnCoord"/> 
    ///     and equal to the current <see cref="LineColumnCoord"/>; 
    ///     false otherwise
    /// </returns>
    public readonly override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (obj is not LineColumnCoord other) return false;
        return MM_Equals(other);
    }

    /// <summary>Gets a hash code for the <see cref="LineColumnCoord"/></summary>
    /// <returns>Hash code for the <see cref="LineColumnCoord"/></returns>
    public readonly override int GetHashCode() => Line;

    #endregion

    #region IEquatable

    /// <summary>
    ///     Checks if the current <see cref="LineColumnCoord"/> 
    ///     is equal to another <see cref="LineColumnCoord"/>
    /// </summary>
    /// <param name="other">Other <see cref="LineColumnCoord"/></param>
    /// <returns>
    ///     Whether or not the current <see cref="LineColumnCoord"/> 
    ///     is equal to another <see cref="LineColumnCoord"/>
    /// </returns>
    public readonly bool Equals(LineColumnCoord other) => MM_Equals(other);

    #endregion

    #region IComparable

    /// <summary>
    ///     Performs a comparision between the current <see cref="LineColumnCoord"/> 
    ///     and another <see cref="LineColumnCoord"/>
    /// </summary>
    /// <param name="other">Other <see cref="LineColumnCoord"/></param>
    /// <returns>
    ///     Comparison result
    ///     <list type="table">
    ///         <item>
    ///             <term>Less than 0</term>
    ///             <description>
    ///                 Current <see cref="LineColumnCoord"/> is less than 
    ///                 the other <see cref="LineColumnCoord"/>
    ///             </description>
    ///         </item>
    ///         <item>
    ///             <term>Equals 0</term>
    ///             <description>
    ///                 Current <see cref="LineColumnCoord"/> is equal to 
    ///                 the other <see cref="LineColumnCoord"/>
    ///             </description>
    ///         </item>
    ///         <item>
    ///             <term>Greater than 0</term>
    ///             <description>
    ///                 Current <see cref="LineColumnCoord"/> is greater than 
    ///                 the other <see cref="LineColumnCoord"/>
    ///             </description>
    ///         </item>
    ///     </list>
    /// </returns>
    public readonly int CompareTo(LineColumnCoord other)
    {
        if (Line != other.Line)
            return Line - other.Line;
        return Column - other.Column;
    }
    
    #endregion
}