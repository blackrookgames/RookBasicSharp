namespace RookBasicSharp;

/// <summary>Represents a constant</summary>
/// <param name="name">Constant name</param>
/// <param name="value">Constant value</param>
public readonly struct Constant(CaselessString name, Value value)
{
    #region fields

    private readonly CaselessString? f_Name = name;
    private readonly Value f_Value = value;

    #endregion

    #region properties

    /// <summary>Constant name</summary>
    public CaselessString Name => f_Name ?? CaselessString.Empty;

    /// <summary>Constant value</summary>
    public Value Value => f_Value;

    #endregion
}
