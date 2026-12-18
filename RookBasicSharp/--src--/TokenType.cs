
namespace RookBasicSharp;

public enum TokenType
{
    Unknown,

    Identifier,
    Value,

    Let,
    Dim,

    Rem,
    Command,
    End,

    Goto,
    Gosub,
    Return,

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