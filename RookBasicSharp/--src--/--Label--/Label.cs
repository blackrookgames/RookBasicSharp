namespace RookBasicSharp;

/// <summary>Represents a label</summary>
/// <param name="name">Label name</param>
/// <param name="dest">Label destination</param>
public readonly struct Label(string name, LineColumnCoord dest)
{
    #region const

    private const string EmptyName = "";

    #endregion

    #region fields

    private readonly string? f_Name = name;
    private readonly LineColumnCoord f_Dest = dest;

    #endregion

    #region properties

    /// <summary>Label name</summary>
    public string Name => f_Name ?? EmptyName;

    /// <summary>Label destination</summary>
    public LineColumnCoord Dest => f_Dest;

    #endregion
}
