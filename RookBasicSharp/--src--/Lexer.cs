using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;

namespace RookBasicSharp;

/// <summary>Represents a lexical analyzer of raw BASIC code</summary>
public class Lexer : IReadOnlyList<Token>
{
    #region init

    /// <remarks>
    ///     Also accessed by <see cref="Interpreter"/>
    /// </remarks>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="input"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An analysis error occurred
    /// </exception>
    internal Lexer(string input)
    {
        var lines = MM_SplitIntoLines(input);
        List<Token> tokens = [];
        for (int y = 0; y < lines.Length; ++y)
        {
            string line = lines[y];
            bool eol = true; // indicates end of physical line is also end of logical line
            int x = 0;
            while (x < line.Length)
            {
                char c = line[x];
                // Skip whitespace
                if (c <= ' ') { ++x; continue; }
                // Get token coord
                LineColumnCoord coord = new(y + 1, x + 1);
                BasicException unexpected(char c, LineColumnCoord cc) =>
                    new($"Unexpected \'{c}\'", cc);
                // Is this a keyword, identifier, or command call?
                if (c.IsLetterOrUnderscore())
                {
                    // Extract ID
                    var xend = x;
                    while (xend < line.Length)
                    {
                        if (!line[xend].IsLetterDigitOrUnderscore())
                            break;
                        ++xend;
                    }
                    var identifier = line[x..xend];
                    // Is it a comment?
                    if (identifier.Equals("REM", StringComparison.OrdinalIgnoreCase))
                    {
                        x = line.Length;
                        continue;
                    }
                    // No! Make sure a line-continuation symbol has not been given
                    if (!eol) unexpected(c, coord);
                    // What is it?
                    if (!KEYWORDS.TryGetValue(identifier, out var tokenType))
                        tokenType = TokenType.Identifier;
                    tokens.Add(new(tokenType, coord, identifier));
                    // Next
                    x = xend;
                    continue;
                }
                // No! Is this a comment?
                if (c == '\'')
                {
                    x = line.Length;
                    continue;
                }
                // No! Make sure a line-continuation symbol has not been given
                if (!eol) unexpected(c, coord);
                // Is this a number?
                if (c.IsDigit() || c == '.')
                {
                    // Extract digits
                    var xend = x;
                    while (xend < line.Length)
                    {
                        var cc = line[xend];
                        if (!(cc.IsLetterDigitOrUnderscore() || cc == '.'))
                            break;
                        ++xend;
                    }
                    var digits = line[x..xend];
                    // Make sure number is valid
                    if (!MM_TryParseReal(digits, out var value))
                        throw new BasicException($"{digits} is not a valid number.", coord);
                    // Add number
                    tokens.Add(new(coord, digits, value));
                    // Next
                    x = xend;
                    continue;
                }
                // No! Is this a constant?
                if (c == '#')
                {
                    // Extract name
                    var xend = x + 1;
                    while (xend < line.Length)
                    {
                        if (!line[xend].IsLetterDigitOrUnderscore())
                            break;
                        ++xend;
                    }
                    var name = line[x..xend];
                    // Add number
                    tokens.Add(new(TokenType.Constant, coord, name));
                    // Next
                    x = xend;
                    continue;
                }
                // No! Is this a string?
                if (c == '"')
                {
                    // Extract string
                    if (!MM_TryExtractString(line, x + 1, out var xend, out var str))
                        throw new BasicException(str, new(y + 1, xend + 1));
                    // Add string
                    tokens.Add(new(coord, str, new Value(str)));
                    // Next
                    x = xend;
                    continue;
                }
                // No! Is this an equality sign?
                if (c == '=')
                {
                    // Skip subsequent equals (so == is interpretted properly)
                    var xend = x;
                    while (xend < line.Length && line[xend] == '=') ++xend;
                    // Add token
                    tokens.Add(new(TokenType.Equal, coord, line[x..xend]));
                    // Next
                    x = xend;
                    continue;
                }
                // No! Is this an greater/less sign?
                if (c == '<' || c == '>')
                {
                    TokenType tokenType;
                    var xend = x + 1;
                    if (xend < line.Length)
                    {
                        // Is there an equals sign following?
                        if (line[xend] == '=')
                        {
                            // Skip subsequent equals
                            while (xend < line.Length && line[xend] == '=') ++xend;
                            // Set token type
                            tokenType = (c == '<') ? TokenType.LessEqual : TokenType.MoreEqual;
                            goto moreLessFound;
                        }
                        // No! Is there an opposite sign following?
                        if (line[xend] == ((c == '<') ? '>' : '<'))
                        {
                            ++xend;
                            // Set token type
                            tokenType = TokenType.NotEqual;
                            goto moreLessFound;
                        }
                    }
                    tokenType = (c == '<') ? TokenType.Less : TokenType.More;
                moreLessFound:
                    // Add token
                    tokens.Add(new(tokenType, coord, line[x..xend]));
                    // Next
                    x = xend;
                    continue;
                }
                // No! Is this an inequality sign?
                if (c == '!')
                {
                    // Make sure there is an equals sign following?
                    var xend = x + 1;
                    if (!(xend < line.Length && line[xend] == '='))
                        throw unexpected(line[xend], new(y, xend));
                    // Skip subsequent equals
                    while (xend < line.Length && line[xend] == '=')
                        ++xend;
                    // Add token
                    tokens.Add(new(TokenType.NotEqual, coord, line[x..xend]));
                    // Next
                    x = xend;
                    continue;
                }
                // No! Is this a line continuation?
                if (c == '\\')
                {
                    eol = false;
                    ++x;
                    continue;
                }
                // No
                tokens.Add(new(c switch {
                    ':' => TokenType.Colon,
                    ';' => TokenType.Semicolon,
                    ',' => TokenType.Comma,
                    '=' => TokenType.Equal,
                    '+' => TokenType.Plus,
                    '-' => TokenType.Minus,
                    '/' => TokenType.Slash,
                    '*' => TokenType.Asterisk,
                    '^' => TokenType.Caret,
                    '(' => TokenType.LParen,
                    ')' => TokenType.RParen,
                    '[' => TokenType.LSqu,
                    ']' => TokenType.RSqu,
                    _ => throw unexpected(c, coord)
                }, coord, c.ToString()));
                ++x;
            }
            // Add EOL token
            if (eol) tokens.Add(new(TokenType.NewLine, new(y + 1, x + 1), ""));
        }
        // Make sure last token is EOL
        if (tokens.Count == 0 || tokens[^1].Type != TokenType.NewLine)
            tokens.Add(new(TokenType.NewLine, new(lines.Length + 1, 1), ""));
        // Success!!!
        f_Tokens = tokens;
        f_CurrentIndex = 0;
        f_Current = f_Tokens[0];
        
    }

    #endregion

    #region const

    private static readonly ImmutableDictionary<string, TokenType> KEYWORDS =
        new Dictionary<string, TokenType>(StringComparer.OrdinalIgnoreCase) {
        { "LET", TokenType.Let },
        { "DIM", TokenType.Dim },
        { "CONST", TokenType.Const },
        { "END", TokenType.End },
        { "GOTO", TokenType.Goto },
        { "GOSUB", TokenType.Gosub },
        { "RETURN", TokenType.Return },
        { "DEF", TokenType.Def },
        { "ENDDEF", TokenType.EndDef },
        { "LOCAL", TokenType.Local },
        { "IF", TokenType.If },
        { "ENDIF", TokenType.EndIf },
        { "THEN", TokenType.Then },
        { "ELSE", TokenType.Else },
        { "ELSEIF", TokenType.ElseIf },
        { "FOR", TokenType.For },
        { "TO", TokenType.To },
        { "STEP", TokenType.Step },
        { "NEXT", TokenType.Next },
        { "WHILE", TokenType.While },
        { "WEND", TokenType.WEnd },
        { "CONTINUE", TokenType.Continue },
        { "BREAK", TokenType.Break },
        { "DATA", TokenType.Data },
        { "READ", TokenType.Read },
        { "RESTORE", TokenType.Restore },
        { "OUT", TokenType.Out },
        { "OR", TokenType.Or },
        { "AND", TokenType.And },
        { "NOT", TokenType.Not },
    }.ToImmutableDictionary(StringComparer.OrdinalIgnoreCase);

    #endregion

    #region fields

    private readonly IReadOnlyList<Token> f_Tokens;
    private int f_CurrentIndex;
    private Token f_Current;

    #endregion

    #region properties

    /// <summary>Index of current token</summary>
    public int CurrentIndex => f_CurrentIndex;

    /// <summary>Current token</summary>
    public Token Current => f_Current;

    #endregion

    #region private methods

    private static string[] MM_SplitIntoLines(string input,
        [CallerArgumentExpression(nameof(input))] string? inputParam = null)
    {
        try
        {
            List<string> lines = [];
            StringBuilder sb = new();
            int pos = 0;
            while (pos < input.Length)
            {
                char c = input[pos];
                if (c == '\n')
                {
                    lines.Add(sb.ToString());
                    sb.Clear();
                    ++pos;
                    if (pos < input.Length && input[pos] == '\r')
                        ++pos;
                    continue;
                }
                if (c == '\r')
                {
                    lines.Add(sb.ToString());
                    sb.Clear();
                    ++pos;
                    if (pos < input.Length && input[pos] == '\n')
                        ++pos;
                    continue;
                }
                sb.Append(c);
                ++pos;
            }
            lines.Add(sb.ToString());
            return [..lines];
        }
        catch when (input is null)
        { throw new ArgumentNullException(inputParam); }
    }

    private static bool MM_TryParseReal(string? s, out Value value)
    {
        if (s is not null)
        {
            if (s.Length > 0)
            {
                // Can it be parsed as binary or hexadecimal?
                if (s.Length >= 2 && s[0] == '0')
                {
                    var notation = s[1];
                    // Is it in binary notation
                    if (notation == 'b' || notation == 'B')
                    {
                        // Make sure value isn't too short
                        if (s.Length == 2) goto fail;
                        // Make sure value isn't too long
                        if ((s.Length - 2) > 64) goto fail;
                        // Parse value
                        ulong v = 0;
                        for (int i = 2; i < s.Length; ++i)
                        {
                            var c = s[i];
                            v <<= 1;
                            if (c == '0' || c == '1')
                                v |= c - (ulong)'0';
                            else
                                goto fail;
                        }
                        value = new(v);
                        return true;
                    }
                    // Is it in hexadecimal notation
                    if (notation == 'x' || notation == 'X')
                    {
                        // Make sure value isn't too short
                        if (s.Length == 2) goto fail;
                        // Make sure value isn't too long
                        if ((s.Length - 2) > 16) goto fail;
                        // Parse value
                        ulong v = 0;
                        for (int i = 2; i < s.Length; ++i)
                        {
                            var c = s[i];
                            v <<= 4;
                            if (c >= '0' && c <= '9')
                                v |= c - (ulong)'0';
                            else if (c >= 'A' && c <= 'F')
                                v |= 10 + (ulong)(c - 'A');
                            else if (c >= 'a' && c <= 'f')
                                v |= 10 + (ulong)(c - 'a');
                            else
                                goto fail;
                        }
                        value = new(v);
                        return true;
                    }
                }
                // Parse as decimal
                return Value.TryParseReal(s, out value);
            }
        }
    fail:
        value = default;
        return false;
    }

    /// <param name="end">Ending index of extraction (or index of extraction failure)</param>
    /// <param name="result">Extracted string (or error message if extraction failed)</param>
    /// <remarks>
    ///     Assume
    ///     <br/>- <paramref name="s"/> is not null
    ///     <br/>- <paramref name="beg"/> &gt;= 0
    ///     <br/>- <paramref name="beg"/> &lt;= <paramref name="s"/>.Length
    /// </remarks>
    private static bool MM_TryExtractString(string s, int beg, out int end, out string result)
    {
        static bool error(string message, out string msgvar)
        {
            msgvar = message;
            return false;
        }
        StringBuilder sb = new();
        end = beg;
        while (end < s.Length)
        {
            var thisChar = s[end];
            if (thisChar == '"')
            {
                ++end;
                break;
            }
            if (thisChar == '\\')
            {
                var seqBeg = end;
                if (++end == s.Length)
                    return error("Unexpected end of string.", out result);
                var cc = char.ToLower(s[end++]);
                var found = true;
                switch (cc)
                {
                    case 'a': sb.Append('\a'); break;
                    case 'b': sb.Append('\b'); break;
                    case 'e': sb.Append((char)0x1B); break;
                    case 'f': sb.Append('\f'); break;
                    case 'n': sb.Append('\n'); break;
                    case 'r': sb.Append('\r'); break;
                    case 't': sb.Append('\t'); break;
                    case 'v': sb.Append('\v'); break;
                    case '\\': sb.Append('\\'); break;
                    case '\'': sb.Append('\''); break;
                    case '\"': sb.Append('\"'); break;
                    case '?': sb.Append('?'); break;
                    default: found = false; break;
                }
                if (!found)
                {
                    // Hexcode
                    int digits;
                    switch (cc)
                    {
                        case 'x':
                            digits = 2;
                            break;
                        case 'u':
                            digits = 4;
                            break;
                        default:
                            end = seqBeg;
                            return error("Unrecognized escape sequence.", out result);
                    }
                    // Make sure there's room
                    if ((end + digits) > s.Length)
                    {
                        end = s.Length;
                        return error("Unexpected end of string.", out result);
                    }
                    // Extract character code
                    char c = '\0';
                    for (int i = 0; i < digits; ++i)
                    {
                        cc = s[end++];
                        c <<= 4;
                        if (cc >= '0' && cc <= '9')
                        {
                            c |= (char)(cc - '0');
                        }
                        else if (cc >= 'A' && cc <= 'F')
                        {
                            c |= (char)(10 + (cc - 'A'));
                        }
                        else if (cc >= 'a' && cc <= 'f')
                        {
                            c |= (char)(10 + (cc - 'a'));
                        }
                        else
                        {
                            end = seqBeg;
                            return error($"Invalid {digits * 4}-bit character value.", out result);
                        }
                    }
                    sb.Append(c);
                }
            }
            else
            {
                sb.Append(thisChar);
                ++end;
            }
        }
        result = sb.ToString();
        return true;
    }

    #endregion

    #region methods

    /// <summary>Gets the index of the token with the specified line/column coordinates</summary>
    /// <param name="coord">Line/column coordinates</param>
    /// <returns>
    ///     Index of the token with the specified line/column coordinates 
    ///     (or -1 if no token with the specified coordinates could be found)
    /// </returns>
    public int IndexOf(LineColumnCoord coord)
    {
        // Binary search (since the list is in order)
        int beg = 0;
        int end = f_Tokens.Count;
        while (beg < end)
        {
            int mid = (beg + end) / 2;
            var token = f_Tokens[mid];
            if (token.Location == coord)
                return mid;
            if (token.Location < coord)
                beg = mid + 1;
            else
                end = mid;
        }
        return -1;
    }

    /// <summary>Attempts to move to the next token</summary>
    /// <returns>True if successful; false if already at last token</returns>
    public bool TryNext()
    {
        if ((f_CurrentIndex + 1) < f_Tokens.Count)
        {
            f_Current = f_Tokens[++f_CurrentIndex];
            return true;
        }
        return false;
    }

    /// <summary>Attempts to move to the previous token</summary>
    /// <returns>True if successful; false if already at first token</returns>
    public bool TryPrev()
    {
        if (f_CurrentIndex > 0)
        {
            f_Current = f_Tokens[--f_CurrentIndex];
            return true;
        }
        return false;
    }

    /// <summary>Moves to the next token</summary>
    /// <exception cref="BasicException">
    ///     Unexpected end of code
    /// </exception>
    public void Next()
    {
        if (TryNext()) return;
        throw new BasicException("Unexpected end of code.", f_Current.Location);
    }

    /// <summary>Moves to the previous token</summary>
    /// <exception cref="BasicException">
    ///     Already at first token
    /// </exception>
    public void Prev()
    {
        if (TryPrev()) return;
        throw new BasicException("Already at first token.", f_Current.Location);
    }

    /// <summary>Attempts to peek at the next token</summary>
    /// <param name="next">Next token</param>
    /// <returns>True if successful; false if already at last token</returns>
    public bool TryPeekNext(out Token next)
    {
        if ((f_CurrentIndex + 1) < f_Tokens.Count)
        {
            next = f_Tokens[f_CurrentIndex + 1];
            return true;
        }
        next = default;
        return false;
    }

    /// <summary>Attempts to peek at the previous token</summary>
    /// <param name="prev">Previous token</param>
    /// <returns>True if successful; false if already at first token</returns>
    public bool TryPeekPrev(out Token prev)
    {
        if (f_CurrentIndex > 0)
        {
            prev = f_Tokens[f_CurrentIndex - 1];
            return true;
        }
        prev = default;
        return false;
    }

    /// <summary>Peeks at the next token</summary>
    /// <returns>Next token</returns>
    /// <exception cref="BasicException">
    ///     Unexpected end of code
    /// </exception>
    public Token PeekNext()
    {
        if (TryPeekNext(out var token)) return token;
        throw new BasicException("Unexpected end of code.", f_Current.Location);
    }

    /// <summary>Peeks at the previous token</summary>
    /// <returns>Previous token</returns>
    /// <exception cref="BasicException">
    ///     Already at first token
    /// </exception>
    public Token PeekPrev()
    {
        if (TryPeekPrev(out var token)) return token;
        throw new BasicException("Already at first token.", f_Current.Location);
    }

    /// <summary>Moves to the token at the specified line/column coordinates</summary>
    /// <param name="lineCol">Line/column coordinates</param>
    /// <exception cref="BasicException">
    ///     No token found at the specified coordinates
    /// </exception>
    public void Goto(LineColumnCoord lineCol)
    {
        var index = IndexOf(lineCol);
        if (index < 0)
            throw new BasicException("Could not find a token at the specified line and column.");
        f_CurrentIndex = index;
        f_Current = f_Tokens[f_CurrentIndex];
    }

    /// <summary>Moves to the token at the specified index</summary>
    /// <param name="index">Index of token</param>
    /// <exception cref="ArgumentOutOfRangeException">
    ///     <paramref name="index"/> is out of range
    /// </exception>
    public void Goto(int index)
    {
        try
        { 
            f_Current = f_Tokens[index];
            f_CurrentIndex = index;
        }
        catch when (index < 0 || index >= f_Tokens.Count)
        { throw new ArgumentOutOfRangeException(nameof(index)); }
    }

    #endregion

    #region IReadOnlyList

    /// <summary>Gets the token at the specified index</summary>
    /// <param name="index">Index of token</param>
    /// <returns>Token at the specified index</returns>
    /// <exception cref="IndexOutOfRangeException">
    ///     <paramref name="index"/> is out of range
    /// </exception>
    public Token this[int index]
    {
        get
        {
            try
            { return f_Tokens[index]; }
            catch when (index < 0 || index >= f_Tokens.Count)
            { throw new IndexOutOfRangeException(); }
        }
    }

    /// <summary>Number of tokens</summary>
    public int Count => f_Tokens.Count;

    /// <summary>Gets an enumerator thru the tokens</summary>
    /// <returns>Enumerator thru the tokens</returns>
    public IEnumerator<Token> GetEnumerator() => f_Tokens.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => f_Tokens.GetEnumerator();

    #endregion
}

