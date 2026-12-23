
namespace RookBasicSharp;

public enum TokenType
{
    Unknown,

    Identifier,
    Constant,
    Value,

    Let,
    Dim,
    Const,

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

    While,
    WEnd,

    Continue,
    Break,

    Data,
    Read,
    Restore,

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