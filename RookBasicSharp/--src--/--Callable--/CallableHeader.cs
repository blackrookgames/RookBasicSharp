using System;
using System.Text;

namespace RookBasicSharp;

/// <summary>Represents the header of a callable item</summary>
public readonly struct CallableHeader :
    IEquatable<CallableHeader>, IComparable<CallableHeader>
{
    #region init

    private CallableHeader(CaselessString name, bool special, int inputCount, int outputCount)
    {
        f_Name = name;
        f_Special = special;
        f_InputCount = inputCount;
        f_OutputCount = outputCount;
    }

    #endregion

    #region fields

    private readonly CaselessString? f_Name;
    private readonly bool f_Special;
    private readonly int f_InputCount;
    private readonly int f_OutputCount;

    #endregion

    #region properties

    /// <summary>Name of user-defined item (case-insensitive)</summary>
    public CaselessString Name => f_Name ?? CaselessString.Empty;

    /// <summary>Whether or not this is a special command</summary>
    public bool Special => f_Special;

    /// <summary>
    ///     Number of input arguments (negative means item 
    ///     accepts any number of input arguments)
    /// </summary>
    /// <remarks>Meaningless for special commands</remarks>
    public int InputCount => f_InputCount;

    /// <summary>
    ///     Number of output arguments (negative means item 
    ///     accepts any number of output arguments)
    /// </summary>
    /// <remarks>Meaningless for special commands</remarks>
    public int OutputCount => f_OutputCount;

    #endregion

    #region private methods

    private static bool MM_CountEquals(int a, int b)
    {
        if (a < 0 && b < 0) return true;
        return a == b;
    }

    private static int MM_CountCompare(int a, int b)
    {
        if (a < 0 && b < 0) return 0;
        return a - b;
    }

    private bool MM_Equals(CallableHeader other)
    {
        // Compare names (use property, NOT field)
        if (Name != other.Name)
            return false;
        // Check if special?
        if (f_Special != other.f_Special)
            return false;
        if (f_Special) // Ignore input/output counts if special
            return true;
        // Compare input count
        if (!MM_CountEquals(f_InputCount, other.f_InputCount))
            return false;
        // Compare output count
        if (!MM_CountEquals(f_OutputCount, other.f_OutputCount))
            return false;
        // Equality!!!
        return true;
    }

    private int MM_CompareTo(CallableHeader other)
    {
        // Compare names (use property, NOT field)
        var cmp = Name.CompareTo(other.Name);
        if (cmp != 0) return cmp;
        // Check if special?
        if (f_Special != other.f_Special)
            return f_Special ? (-1) : 1;
        if (f_Special) // Ignore input/output counts if special
            return 0;
        // Compare input count
        cmp = MM_CountCompare(f_InputCount, other.f_InputCount);
        if (cmp != 0) return cmp;
        // Compare output count
        cmp = MM_CountCompare(f_OutputCount, other.f_OutputCount);
        if (cmp != 0) return cmp;
        // Equality!!!
        return 0;
    }

    #endregion

    #region methods

    /// <summary>Creates a header for a regular command/function</summary>
    /// <param name="name">Name of user-defined item (case-insensitive)</param>
    /// <param name="inputCount">
    ///     Number of input arguments (negative means item 
    ///     accepts any number of input arguments)
    /// </param>
    /// <param name="outputCount">
    ///     Number of output arguments (negative means item 
    ///     accepts any number of output arguments)
    /// </param>
    /// <returns>Created header</returns>
    public static CallableHeader CreateRegular(CaselessString name, int inputCount, int outputCount) =>
        new(name, false, inputCount, outputCount);

    /// <summary>Creates a header for a special command</summary>
    /// <param name="name">Name of user-defined item (case-insensitive)</param>
    /// <returns>Created header</returns>
    public static CallableHeader CreateSpecial(CaselessString name) =>
        new(name, true, 0, 0);

    #endregion

    #region operators

    /// <summary>Equal-to operator</summary>
    /// <param name="a">Value A</param>
    /// <param name="b">Value B</param>
    /// <returns>Result</returns>
    public static bool operator ==(CallableHeader a, CallableHeader b) =>
        a.MM_Equals(b);
        
    /// <summary>Not-equal-to operator</summary>
    /// <param name="a">Value A</param>
    /// <param name="b">Value B</param>
    /// <returns>Result</returns>
    public static bool operator !=(CallableHeader a, CallableHeader b) =>
        !a.MM_Equals(b);
        
    /// <summary>Less-than operator</summary>
    /// <param name="a">Value A</param>
    /// <param name="b">Value B</param>
    /// <returns>Result</returns>
    public static bool operator <(CallableHeader a, CallableHeader b) =>
        a.MM_CompareTo(b) < 0;
        
    /// <summary>Greater-than operator</summary>
    /// <param name="a">Value A</param>
    /// <param name="b">Value B</param>
    /// <returns>Result</returns>
    public static bool operator >(CallableHeader a, CallableHeader b) =>
        a.MM_CompareTo(b) > 0;

    /// <summary>Less-than-or-equal-to operator</summary>
    /// <param name="a">Value A</param>
    /// <param name="b">Value B</param>
    /// <returns>Result</returns>
    public static bool operator <=(CallableHeader a, CallableHeader b) =>
        a.MM_CompareTo(b) <= 0;

    /// <summary>Greater-than-or-equal-to operator</summary>
    /// <param name="a">Value A</param>
    /// <param name="b">Value B</param>
    /// <returns>Result</returns>
    public static bool operator >=(CallableHeader a, CallableHeader b) =>
        a.MM_CompareTo(b) >= 0;

    #endregion

    #region object

    /// <summary>Creates a string representation of the <see cref="CallableHeader"/></summary>
    /// <returns>String representation of the <see cref="CallableHeader"/></returns>
    public readonly override string ToString()
    {
        StringBuilder sb = new();
        sb.Append(f_Name?.ToString());
        if (Special)
        {
            sb.Append(" **");
        }
        else
        {
            // Left side
            if (f_OutputCount == 1)
                sb.Append('(');
            else if (f_InputCount != 0)
                sb.Append(' ');
            // Input arguments
            if (f_InputCount >= 0)
            {
                for (int i = 0; i < f_InputCount; ++i)
                {
                    if (i > 0) sb.Append(',');
                    sb.Append($"arg{i}");
                }
            }
            else
            {
                sb.Append('*');
            }
            // Output arguments
            if (f_OutputCount != 0)
            {
                if (f_OutputCount != 1)
                {
                    sb.Append(" OUT ");
                    if (f_OutputCount > 0)
                    {
                        for (int i = 0; i < f_OutputCount; ++i)
                        {
                            if (i > 0) sb.Append(',');
                            sb.Append($"out{i}");
                        }
                    }
                    else
                    {
                        sb.Append('*');
                    }
                }
                else
                {
                    sb.Append(')');
                }
            }
        }
        return sb.ToString();
    }

    /// <summary>
    ///     Checks if the specified object is a <see cref="CallableHeader"/> 
    ///     and equal to the current <see cref="CallableHeader"/>
    /// </summary>
    /// <param name="obj">Object to check</param>
    /// <returns>
    ///     True if the specified object is a <see cref="CallableHeader"/> 
    ///     and equal to the current <see cref="CallableHeader"/>; 
    ///     false otherwise
    /// </returns>
    public readonly override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (obj is not CallableHeader other) return false;
        return MM_Equals(other);
    }

    /// <summary>Gets a hash code for the <see cref="CallableHeader"/></summary>
    /// <returns>Hash code for the <see cref="CallableHeader"/></returns>
    public readonly override int GetHashCode()
    {
        return Name.GetHashCode(); // Get property, NOT field
    }

    #endregion

    #region IEquatable

    /// <summary>
    ///     Checks if the current <see cref="CallableHeader"/> 
    ///     is equal to another <see cref="CallableHeader"/>
    /// </summary>
    /// <param name="other">Other <see cref="CallableHeader"/></param>
    /// <returns>
    ///     Whether or not the current <see cref="CallableHeader"/> 
    ///     is equal to another <see cref="CallableHeader"/>
    /// </returns>
    public readonly bool Equals(CallableHeader other) => MM_Equals(other);

    #endregion

    #region IComparable

    /// <summary>
    ///     Performs a comparision between the current <see cref="CallableHeader"/> 
    ///     and another <see cref="CallableHeader"/>
    /// </summary>
    /// <param name="other">Other <see cref="CallableHeader"/></param>
    /// <returns>
    ///     Comparison result
    ///     <list type="table">
    ///         <item>
    ///             <term>Less than 0</term>
    ///             <description>
    ///                 Current <see cref="CallableHeader"/> is less than 
    ///                 the other <see cref="CallableHeader"/>
    ///             </description>
    ///         </item>
    ///         <item>
    ///             <term>Equals 0</term>
    ///             <description>
    ///                 Current <see cref="CallableHeader"/> is equal to 
    ///                 the other <see cref="CallableHeader"/>
    ///             </description>
    ///         </item>
    ///         <item>
    ///             <term>Greater than 0</term>
    ///             <description>
    ///                 Current <see cref="CallableHeader"/> is greater than 
    ///                 the other <see cref="CallableHeader"/>
    ///             </description>
    ///         </item>
    ///     </list>
    /// </returns>
    public readonly int CompareTo(CallableHeader other) => MM_CompareTo(other);
    
    #endregion
}