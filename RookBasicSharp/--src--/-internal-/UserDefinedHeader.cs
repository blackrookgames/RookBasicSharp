using System;
using System.Text;

namespace RookBasicSharp;

/// <summary>Represents the header of a user-defined item</summary>
/// <param name="name">Name of user-defined item (case-insensitive)</param>
/// <param name="inputCount">
///     Number of input arguments (negative means item 
///     accepts any number of input arguments)
/// </param>
/// <param name="outputCount">
///     Number of output arguments (negative means item 
///     accepts any number of output arguments)
/// </param>
internal readonly struct UserDefinedHeader(
    string name, int inputCount, int outputCount) :
    IEquatable<UserDefinedHeader>, IComparable<UserDefinedHeader>
{
    #region fields

    private readonly string? f_Name = name;
    private readonly int f_InputCount = inputCount;
    private readonly int f_OutputCount = outputCount;

    #endregion

    #region properties

    /// <summary>Name of user-defined item (case-insensitive)</summary>
    public string Name => f_Name ?? "";

    /// <summary>
    ///     Number of input arguments (negative means item 
    ///     accepts any number of input arguments)
    /// </summary>
    public int InputCount => f_InputCount;

    /// <summary>
    ///     Number of output arguments (negative means item 
    ///     accepts any number of output arguments)
    /// </summary>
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

    private bool MM_Equals(UserDefinedHeader other)
    {
        // Compare names (use property, NOT field)
        if (!string.Equals(Name, other.Name, StringComparison.OrdinalIgnoreCase))
            return false;
        // Compare input count
        if (!MM_CountEquals(f_InputCount, other.f_InputCount))
            return false;
        // Compare output count
        if (!MM_CountEquals(f_OutputCount, other.f_OutputCount))
            return false;
        // Equality!!!
        return true;
    }

    private int MM_CompareTo(UserDefinedHeader other)
    {
        // Compare names (use property, NOT field)
        var cmp = string.Compare(Name, other.Name, StringComparison.OrdinalIgnoreCase);
        if (cmp != 0) return cmp;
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

    #region operators

    public static bool operator ==(UserDefinedHeader a, UserDefinedHeader b) =>
        a.MM_Equals(b);
    public static bool operator !=(UserDefinedHeader a, UserDefinedHeader b) =>
        !a.MM_Equals(b);
    public static bool operator <(UserDefinedHeader a, UserDefinedHeader b) =>
        a.MM_CompareTo(b) < 0;
    public static bool operator >(UserDefinedHeader a, UserDefinedHeader b) =>
        a.MM_CompareTo(b) > 0;
    public static bool operator <=(UserDefinedHeader a, UserDefinedHeader b) =>
        a.MM_CompareTo(b) <= 0;
    public static bool operator >=(UserDefinedHeader a, UserDefinedHeader b) =>
        a.MM_CompareTo(b) >= 0;

    #endregion

    #region object

    /// <summary>Creates a string representation of the <see cref="UserDefinedHeader"/></summary>
    /// <returns>String representation of the <see cref="UserDefinedHeader"/></returns>
    public readonly override string ToString()
    {
        StringBuilder sb = new();
        // Name
        sb.Append(f_Name?.ToUpper());
        // Left side
        if (f_OutputCount != 1)
            sb.Append(' ');
        else
            sb.Append('(');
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
        // Success!!!
        return sb.ToString();
    }

    /// <summary>
    ///     Checks if the specified object is a <see cref="UserDefinedHeader"/> 
    ///     and equal to the current <see cref="UserDefinedHeader"/>
    /// </summary>
    /// <param name="obj">Object to check</param>
    /// <returns>
    ///     True if the specified object is a <see cref="UserDefinedHeader"/> 
    ///     and equal to the current <see cref="UserDefinedHeader"/>; 
    ///     false otherwise
    /// </returns>
    public readonly override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (obj is not UserDefinedHeader other) return false;
        return MM_Equals(other);
    }

    /// <summary>Gets a hash code for the <see cref="UserDefinedHeader"/></summary>
    /// <returns>Hash code for the <see cref="UserDefinedHeader"/></returns>
    public readonly override int GetHashCode() => Name.GetHashCode(); // Get property, NOT field

    #endregion

    #region IEquatable

    /// <summary>
    ///     Checks if the current <see cref="UserDefinedHeader"/> 
    ///     is equal to another <see cref="UserDefinedHeader"/>
    /// </summary>
    /// <param name="other">Other <see cref="UserDefinedHeader"/></param>
    /// <returns>
    ///     Whether or not the current <see cref="UserDefinedHeader"/> 
    ///     is equal to another <see cref="UserDefinedHeader"/>
    /// </returns>
    public readonly bool Equals(UserDefinedHeader other) => MM_Equals(other);

    #endregion

    #region IComparable

    /// <summary>
    ///     Performs a comparision between the current <see cref="UserDefinedHeader"/> 
    ///     and another <see cref="UserDefinedHeader"/>
    /// </summary>
    /// <param name="other">Other <see cref="UserDefinedHeader"/></param>
    /// <returns>
    ///     Comparison result
    ///     <list type="table">
    ///         <item>
    ///             <term>Less than 0</term>
    ///             <description>
    ///                 Current <see cref="UserDefinedHeader"/> is less than 
    ///                 the other <see cref="UserDefinedHeader"/>
    ///             </description>
    ///         </item>
    ///         <item>
    ///             <term>Equals 0</term>
    ///             <description>
    ///                 Current <see cref="UserDefinedHeader"/> is equal to 
    ///                 the other <see cref="UserDefinedHeader"/>
    ///             </description>
    ///         </item>
    ///         <item>
    ///             <term>Greater than 0</term>
    ///             <description>
    ///                 Current <see cref="UserDefinedHeader"/> is greater than 
    ///                 the other <see cref="UserDefinedHeader"/>
    ///             </description>
    ///         </item>
    ///     </list>
    /// </returns>
    public readonly int CompareTo(UserDefinedHeader other) => MM_CompareTo(other);
    
    #endregion
}