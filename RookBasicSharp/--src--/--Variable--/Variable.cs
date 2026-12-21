namespace RookBasicSharp;

/// <summary>Represents a variable</summary>
public readonly struct Variable
{
    #region init

    public Variable(string name, Value value = default)
    {
        f_Name = name;
        f_ValueRef = new() { Value = value, };
    }

    #endregion

    #region const

    private const string EmptyName = "";
    private static readonly ValueRef EmptyValueRef = new();

    #endregion

    #region fields

    private readonly string? f_Name;
    private readonly ValueRef? f_ValueRef;

    #endregion

    #region properties

    /// <summary>Variable name</summary>
    public string Name => f_Name ?? EmptyName;

    /// <summary>Reference to variable value</summary>
    public ValueRef ValueRef => f_ValueRef ?? EmptyValueRef;

    #endregion
}
