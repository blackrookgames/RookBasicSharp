using System;
using System.Collections;
using System.Collections.Generic;

namespace RookBasicSharp;

/// <summary>Represents a case-insensitive string</summary>
public class CaselessString : IReadOnlyList<char>,
    IEquatable<CaselessString>, IComparable<CaselessString>,
    IEquatable<string>, IComparable<string>
{
    #region init

    /// <summary>Initializer for <see cref="CaselessString"/></summary>
    /// <param name="src">Source</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="src"/> is null
    /// </exception>
    public CaselessString(string src)
    {
        ArgumentNullException.ThrowIfNull(src);
        f_Src = src;
    }

    #endregion

    #region const

    private const StringComparison CMP = StringComparison.OrdinalIgnoreCase;

    /// <summary>Empty string</summary>
    public static readonly CaselessString Empty = new("");

    #endregion

    #region fields

    private readonly string f_Src;

    #endregion

    #region property

    /// <summary>Number of characters in string</summary>
    public int Length => f_Src.Length;

    #endregion

    #region private methods

    private IEnumerator<char> MM_GetEnumerator()
    {
        foreach (var c in f_Src)
            yield return char.ToUpperInvariant(c);
    }

    private static bool MM_Equal(string? a, string? b) =>
        string.Equals(a, b, CMP);

    private static int MM_Compare(string? a, string? b) =>
        string.Compare(a, b, CMP);
    
    private static bool MM_LessThan(string? a, string? b) =>
        MM_Compare(a, b) < 0;
        
    private static bool MM_GreaterThan(string? a, string? b) =>
        MM_Compare(a, b) > 0;
        
    private static bool MM_LessEqual(string? a, string? b) =>
        MM_Compare(a, b) <= 0;
        
    private static bool MM_GreaterEqual(string? a, string? b) =>
        MM_Compare(a, b) >= 0;

    #endregion

    #region operators

    /// <summary>Equal-to operator</summary>
    /// <param name="a">Value A</param>
    /// <param name="b">Value B</param>
    /// <returns>Result</returns>
    public static bool operator ==(CaselessString? a, CaselessString? b) =>
        MM_Equal(a?.f_Src, b?.f_Src);
        
    /// <summary>Not-equal-to operator</summary>
    /// <param name="a">Value A</param>
    /// <param name="b">Value B</param>
    /// <returns>Result</returns>
    public static bool operator !=(CaselessString? a, CaselessString? b) =>
        !MM_Equal(a?.f_Src, b?.f_Src);
        
    /// <summary>Less-than operator</summary>
    /// <param name="a">Value A</param>
    /// <param name="b">Value B</param>
    /// <returns>Result</returns>
    public static bool operator <(CaselessString? a, CaselessString? b) =>
        MM_LessThan(a?.f_Src, b?.f_Src);
        
    /// <summary>Greater-than operator</summary>
    /// <param name="a">Value A</param>
    /// <param name="b">Value B</param>
    /// <returns>Result</returns>
    public static bool operator >(CaselessString? a, CaselessString? b) =>
        MM_GreaterThan(a?.f_Src, b?.f_Src);

    /// <summary>Less-than-or-equal-to operator</summary>
    /// <param name="a">Value A</param>
    /// <param name="b">Value B</param>
    /// <returns>Result</returns>
    public static bool operator <=(CaselessString? a, CaselessString? b) =>
        MM_LessEqual(a?.f_Src, b?.f_Src);

    /// <summary>Greater-than-or-equal-to operator</summary>
    /// <param name="a">Value A</param>
    /// <param name="b">Value B</param>
    /// <returns>Result</returns>
    public static bool operator >=(CaselessString? a, CaselessString? b) =>
        MM_GreaterEqual(a?.f_Src, b?.f_Src);

    /// <summary>Equal-to operator</summary>
    /// <param name="a">Value A</param>
    /// <param name="b">Value B</param>
    /// <returns>Result</returns>
    public static bool operator ==(CaselessString? a, string? b) =>
        MM_Equal(a?.f_Src, b);
        
    /// <summary>Not-equal-to operator</summary>
    /// <param name="a">Value A</param>
    /// <param name="b">Value B</param>
    /// <returns>Result</returns>
    public static bool operator !=(CaselessString? a, string? b) =>
        !MM_Equal(a?.f_Src, b);
        
    /// <summary>Less-than operator</summary>
    /// <param name="a">Value A</param>
    /// <param name="b">Value B</param>
    /// <returns>Result</returns>
    public static bool operator <(CaselessString? a, string? b) =>
        MM_LessThan(a?.f_Src, b);
        
    /// <summary>Greater-than operator</summary>
    /// <param name="a">Value A</param>
    /// <param name="b">Value B</param>
    /// <returns>Result</returns>
    public static bool operator >(CaselessString? a, string? b) =>
        MM_GreaterThan(a?.f_Src, b);

    /// <summary>Less-than-or-equal-to operator</summary>
    /// <param name="a">Value A</param>
    /// <param name="b">Value B</param>
    /// <returns>Result</returns>
    public static bool operator <=(CaselessString? a, string? b) =>
        MM_LessEqual(a?.f_Src, b);

    /// <summary>Greater-than-or-equal-to operator</summary>
    /// <param name="a">Value A</param>
    /// <param name="b">Value B</param>
    /// <returns>Result</returns>
    public static bool operator >=(CaselessString? a, string? b) =>
        MM_GreaterEqual(a?.f_Src, b);

    /// <summary>Equal-to operator</summary>
    /// <param name="a">Value A</param>
    /// <param name="b">Value B</param>
    /// <returns>Result</returns>
    public static bool operator ==(string? a, CaselessString? b) =>
        MM_Equal(a, b?.f_Src);
        
    /// <summary>Not-equal-to operator</summary>
    /// <param name="a">Value A</param>
    /// <param name="b">Value B</param>
    /// <returns>Result</returns>
    public static bool operator !=(string? a, CaselessString? b) =>
        !MM_Equal(a, b?.f_Src);
        
    /// <summary>Less-than operator</summary>
    /// <param name="a">Value A</param>
    /// <param name="b">Value B</param>
    /// <returns>Result</returns>
    public static bool operator <(string? a, CaselessString? b) =>
        MM_LessThan(a, b?.f_Src);
        
    /// <summary>Greater-than operator</summary>
    /// <param name="a">Value A</param>
    /// <param name="b">Value B</param>
    /// <returns>Result</returns>
    public static bool operator >(string? a, CaselessString? b) =>
        MM_GreaterThan(a, b?.f_Src);

    /// <summary>Less-than-or-equal-to operator</summary>
    /// <param name="a">Value A</param>
    /// <param name="b">Value B</param>
    /// <returns>Result</returns>
    public static bool operator <=(string? a, CaselessString? b) =>
        MM_LessEqual(a, b?.f_Src);

    /// <summary>Greater-than-or-equal-to operator</summary>
    /// <param name="a">Value A</param>
    /// <param name="b">Value B</param>
    /// <returns>Result</returns>
    public static bool operator >=(string? a, CaselessString? b) =>
        MM_GreaterEqual(a, b?.f_Src);

    /// <summary>Converter to <see cref="CaselessString"/></summary>
    /// <param name="src">Source</param>
    public static implicit operator CaselessString(string src) => new(src);

    #endregion

    #region object

    /// <summary>Creates a string representation of the <see cref="CaselessString"/></summary>
    /// <returns>String representation of the <see cref="CaselessString"/></returns>
    public override string ToString() => f_Src.ToUpper();

    /// <summary>
    ///     Checks if the specified object is a <see cref="CaselessString"/> 
    ///     and equal to the current <see cref="CaselessString"/>
    /// </summary>
    /// <param name="obj">Object to check</param>
    /// <returns>
    ///     True if the specified object is a <see cref="CaselessString"/> 
    ///     and equal to the current <see cref="CaselessString"/>; 
    ///     false otherwise
    /// </returns>
    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (obj is CaselessString other0)
            return MM_Equal(f_Src, other0.f_Src);
        if (obj is string other1)
            return MM_Equal(f_Src, other1);
        return false;
    }

    /// <summary>Gets a hash code for the <see cref="CaselessString"/></summary>
    /// <returns>Hash code for the <see cref="CaselessString"/></returns>
    public override int GetHashCode() => f_Src.GetHashCode(CMP);

    #endregion

    #region IReadOnlyList

    /// <summary>Gets the character at the specified index</summary>
    /// <param name="index">Index of character</param>
    /// <returns>Character at the specified index</returns>
    /// <exception cref="IndexOutOfRangeException">
    ///     <paramref name="index"/> is out of range
    /// </exception>
    public char this[int index]
    {
        get
        {
            try
            { return char.ToUpperInvariant(f_Src[index]); }
            catch when (index < 0 || index >= f_Src.Length)
            { throw new IndexOutOfRangeException(); }
        }
    }

    /// <summary>Gets an enumerator thru the characters</summary>
    /// <returns>Enumerator thru the characters</returns>
    public IEnumerator<char> GetEnumerator() => MM_GetEnumerator();

    int IReadOnlyCollection<char>.Count => f_Src.Length;

    IEnumerator IEnumerable.GetEnumerator() => MM_GetEnumerator();

    #endregion

    #region IEquatable

    /// <summary>
    ///     Checks if the current <see cref="CaselessString"/> 
    ///     is equal to another <see cref="CaselessString"/>
    /// </summary>
    /// <param name="other">Other <see cref="CaselessString"/></param>
    /// <returns>
    ///     Whether or not the current <see cref="CaselessString"/> 
    ///     is equal to the other <see cref="CaselessString"/>
    /// </returns>
    public bool Equals(CaselessString? other) => MM_Equal(f_Src, other?.f_Src);

    /// <summary>
    ///     Checks if the current <see cref="CaselessString"/> 
    ///     is equal to a <see cref="string"/>
    /// </summary>
    /// <param name="other"><see cref="string"/> value</param>
    /// <returns>
    ///     Whether or not the current <see cref="CaselessString"/> 
    ///     is equal to the <see cref="string"/>
    /// </returns>
    public bool Equals(string? other) => MM_Equal(f_Src, other);

    #endregion

    #region IComparable

    /// <summary>
    ///     Performs a comparision between the current <see cref="CaselessString"/> 
    ///     and another <see cref="CaselessString"/>
    /// </summary>
    /// <param name="other">Other <see cref="CaselessString"/></param>
    /// <returns>
    ///     Comparison result
    ///     <list type="table">
    ///         <item>
    ///             <term>Less than 0</term>
    ///             <description>
    ///                 Current <see cref="CaselessString"/> is less than 
    ///                 the other <see cref="CaselessString"/>
    ///             </description>
    ///         </item>
    ///         <item>
    ///             <term>Equals 0</term>
    ///             <description>
    ///                 Current <see cref="CaselessString"/> is equal to 
    ///                 the other <see cref="CaselessString"/>
    ///             </description>
    ///         </item>
    ///         <item>
    ///             <term>Greater than 0</term>
    ///             <description>
    ///                 Current <see cref="CaselessString"/> is greater than 
    ///                 the other <see cref="CaselessString"/>
    ///             </description>
    ///         </item>
    ///     </list>
    /// </returns>
    public int CompareTo(CaselessString? other) => MM_Compare(f_Src, other?.f_Src);
    
    /// <summary>
    ///     Performs a comparision between the current <see cref="CaselessString"/> 
    ///     and a <see cref="string"/>
    /// </summary>
    /// <param name="other"><see cref="string"/> value</param>
    /// <returns>
    ///     Comparison result
    ///     <list type="table">
    ///         <item>
    ///             <term>Less than 0</term>
    ///             <description>
    ///                 Current <see cref="CaselessString"/> is less than 
    ///                 the <see cref="string"/>
    ///             </description>
    ///         </item>
    ///         <item>
    ///             <term>Equals 0</term>
    ///             <description>
    ///                 Current <see cref="CaselessString"/> is equal to 
    ///                 the <see cref="string"/>
    ///             </description>
    ///         </item>
    ///         <item>
    ///             <term>Greater than 0</term>
    ///             <description>
    ///                 Current <see cref="CaselessString"/> is greater than 
    ///                 the <see cref="string"/>
    ///             </description>
    ///         </item>
    ///     </list>
    /// </returns>
    public int CompareTo(string? other) => MM_Compare(f_Src, other);
    
    #endregion
}