
namespace RookBasicSharp;

/// <summary>Represents a lexical-analysis token</summary>
/// <param name="type"></param>
/// <param name="location"></param>
/// <param name="operand"></param>
public readonly struct Token(TokenType type, Marker location, string operand)
{
    #region fields

    private readonly TokenType f_Type = type;
    private readonly Marker f_Location = location;
    private readonly string? f_Operand = operand;

    #endregion

    #region properties

    /// <summary>Type</summary>
    public TokenType Type => f_Type;

    /// <summary>Location</summary>
    public Marker Location => f_Location;

    /// <summary>Operand</summary>
    public string Operand => f_Operand ?? "";

    #endregion
}