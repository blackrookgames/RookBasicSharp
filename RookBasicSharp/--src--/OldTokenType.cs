
namespace RookBasicSharp;

public enum OldTokenType
{
    Unknown,

    Identifier,
    Value,

    //Keywords
    Command,
    If,
    EndIf,
    Then,
    Else,
    For,
    To,
    Next,
    Goto,
    Let,
    Gosub,
    Return,
    Rem,
    End,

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

    EOF = -1   //End Of File
}