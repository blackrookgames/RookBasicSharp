
namespace RookBasicSharp;

/// <summary>Represents a lexical-analysis token</summary>
/// <param name="type"></param>
/// <param name="location"></param>
/// <param name="operand"></param>
public readonly struct OldToken(OldTokenType type, LineColumnCoord location, string operand)
{
    #region fields

    private readonly OldTokenType f_Type = type;
    private readonly LineColumnCoord f_Location = location;
    private readonly string? f_Operand = operand;

    #endregion

    #region properties

    /// <summary>Type</summary>
    public OldTokenType Type => f_Type;

    /// <summary>Location</summary>
    public LineColumnCoord Location => f_Location;

    /// <summary>Operand</summary>
    public string Operand => f_Operand ?? "";

    #endregion

    #region methods

    /// <summary>Checks whether or not the token indicates the end of code</summary>
    /// <returns>Whether or not the token indicates the end of code</returns>
    public bool IsEOF() => 
        f_Type == OldTokenType.EOF;
    
    /// <summary>Checks whether or not the token indicates the end of a line in code</summary>
    /// <returns>Whether or not the token indicates the end of a line in code</returns>
    public bool IsEOL() => 
        f_Type == OldTokenType.EOF || f_Type == OldTokenType.NewLine;
    
    /// <summary>Checks whether or not the token indicates the end of a line or a colon</summary>
    /// <returns>Whether or not the token indicates the end of a line or a colon</returns>
    public bool IsEOLOrColon() => 
        f_Type == OldTokenType.EOF || f_Type == OldTokenType.NewLine || f_Type == OldTokenType.Colon;

    #endregion
}