
namespace RookBasicSharp;

/// <summary>Represents a token type</summary>
public enum TokenType
{
    /// <summary>Unknown token</summary>
    Unknown,

    /// <summary>Identifier</summary>
    Identifier,
    /// <summary>Constant</summary>
    Constant,
    /// <summary>Value</summary>
    Value,

    /// <summary>LET statement</summary>
    Let,
    /// <summary>DIM statement</summary>
    Dim,
    /// <summary>CONST statement</summary>
    Const,

    /// <summary>Comment</summary>
    Rem,

    /// <summary>END statement</summary>
    End,

    /// <summary>GOTO statement</summary>
    Goto,
    /// <summary>GOSUB statement</summary>
    Gosub,
    /// <summary>RETURN statement</summary>
    Return,

    /// <summary>DEF statement</summary>
    Def,
    /// <summary>ENDDEF statement</summary>
    EndDef,
    /// <summary>LOCAL statement</summary>
    Local,

    /// <summary>IF statement</summary>
    If,
    /// <summary>ENDIF statement</summary>
    EndIf,
    /// <summary>THEN</summary>
    Then,
    /// <summary>ELSE statement</summary>
    Else,
    /// <summary>ELSEIF statement</summary>
    ElseIf,
    
    /// <summary>FOR statement</summary>
    For,
    /// <summary>TO</summary>
    To,
    /// <summary>STEP</summary>
    Step,
    /// <summary>NEXT statement</summary>
    Next,

    /// <summary>WHILE statement</summary>
    While,
    /// <summary>WEND statement</summary>
    WEnd,

    /// <summary>CONTINUE statement</summary>
    Continue,
    /// <summary>BREAK statement</summary>
    Break,

    /// <summary>DATA statement</summary>
    Data,
    /// <summary>READ statement</summary>
    Read,
    /// <summary>RESTORE statement</summary>
    Restore,

    /// <summary>End of line</summary>
    NewLine,
    /// <summary>Colon</summary>
    Colon,
    /// <summary>Semicolon</summary>
    Semicolon,
    /// <summary>Comma</summary>
    Comma,
    /// <summary>OUT</summary>
    Out,

    /// <summary>Plus</summary>
    Plus,
    /// <summary>Minus</summary>
    Minus,
    /// <summary>Slash</summary>
    Slash,
    /// <summary>Asterisk</summary>
    Asterisk,
    /// <summary>Caret</summary>
    Caret,
    /// <summary>Equal-to</summary>
    Equal,
    /// <summary>Less-than</summary>
    Less,
    /// <summary>Greater-than</summary>
    More,
    /// <summary>Not-equal-to</summary>
    NotEqual,
    /// <summary>Less-than-or-equal-to</summary>
    LessEqual,
    /// <summary>Greater-than-or-equal-to</summary>
    MoreEqual,
    /// <summary>Or</summary>
    Or,
    /// <summary>And</summary>
    And,
    /// <summary>Not</summary>
    Not,

    /// <summary>Left parenthesis</summary>
    LParen,
    /// <summary>Right parenthesis</summary>
    RParen,
    /// <summary>Left square bracket</summary>
    LSqu,
    /// <summary>Right square bracket</summary>
    RSqu,
}