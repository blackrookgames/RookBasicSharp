
namespace RookBasicSharp;

public enum TokenType
{
    Unknown,

    Identifier,
    Value,

    Let,
    Dim,

    Rem,
    End,

    Goto,
    Gosub,
    Return,

    Def,
    EndDef,
    Local,

    If,
    EndIf,
    Then,
    Else,
    ElseIf,
    
    For,
    To,
    Step,
    Next,

    Continue,
    Break,

    NewLine,
    Colon,
    Semicolon,
    Comma,
    Out,

    Plus,
    Minus,
    Slash,
    Asterisk,
    Caret,
    Equal,
    Less,
    More,
    NotEqual,
    LessEqual,
    MoreEqual,
    Or,
    And,
    Not,

    LParen,
    RParen,
    LSqu,
    RSqu,
}