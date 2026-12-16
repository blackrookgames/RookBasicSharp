
namespace RookBasicSharp;

/// <summary>Represents a lexical-analysis token</summary>
public readonly struct Token
{
    #region init

    /// <summary>Initializer for <see cref="Token"/></summary>
    /// <param name="type">Type</param>
    /// <param name="location">Location</param>
    /// <param name="operand">Operand</param>
    public Token(TokenType type, LineColumnCoord location, string operand)
    {
        f_Type = type;
        f_Location = location;
        f_Operand = operand;
    }

    /// <summary>Initializer for <see cref="Token"/></summary>
    /// <param name="location">Location</param>
    /// <param name="operand">Operand</param>
    /// <param name="value">Value</param>
    public Token(LineColumnCoord location, string operand, Value value)
    {
        f_Type = TokenType.Value;
        f_Location = location;
        f_Operand = operand;
        f_Value = value;
    }

    #endregion

    #region fields

    private readonly TokenType f_Type;
    private readonly LineColumnCoord f_Location;
    private readonly string? f_Operand;
    private readonly Value f_Value;

    #endregion

    #region properties

    /// <summary>Type</summary>
    public TokenType Type => f_Type;

    /// <summary>Location</summary>
    public LineColumnCoord Location => f_Location;

    /// <summary>Operand</summary>
    public string Operand => f_Operand ?? "";

    /// <summary>
    ///     Value; meaningless if <see cref="Type"/> 
    ///     does not equal <see cref="TokenType.Value"/>
    /// </summary>
    public Value Value => f_Value;

    #endregion

    #region methods

    /// <summary>Checks whether or not the token indicates the end of code</summary>
    /// <returns>Whether or not the token indicates the end of code</returns>
    public bool IsEOF() => 
        f_Type == TokenType.EOF;
    
    /// <summary>Checks whether or not the token indicates the end of a line in code</summary>
    /// <returns>Whether or not the token indicates the end of a line in code</returns>
    public bool IsEOL() => 
        f_Type == TokenType.EOF || f_Type == TokenType.NewLine;
    
    /// <summary>Checks whether or not the token indicates the end of a line or a colon</summary>
    /// <returns>Whether or not the token indicates the end of a line or a colon</returns>
    public bool IsEOLOrColon() => 
        f_Type == TokenType.EOF || f_Type == TokenType.NewLine || f_Type == TokenType.Colon;

    #endregion
}