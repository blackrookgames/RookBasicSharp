namespace RookBasicSharp;

/// <summary>Represents a variable</summary>
/// <param name="name">Variable name</param>
/// <param name="value">Reference to variable value</param>
public readonly struct Variable(string name, Value value = default)
{
    #region const

    private const string EmptyName = "";
    private static readonly ValueRef EmptyValueRef = new();

    #endregion

    #region fields

    private readonly string? f_Name = name;
    private readonly ValueRef? f_ValueRef = new() { Value = value, };

    #endregion

    #region properties

    /// <summary>Variable name</summary>
    public string Name => f_Name ?? EmptyName;

    /// <summary>Reference to variable value</summary>
    public ValueRef ValueRef => f_ValueRef ?? EmptyValueRef;

    #endregion
}
