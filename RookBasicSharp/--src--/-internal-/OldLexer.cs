using System;
using System.Text;

namespace RookBasicSharp;

internal class OldLexer
{
    #region init

    /// <remarks>
    ///     Assume
    ///     <br/>- <paramref name="interpreter"/> is not null
    ///     <br/><br/>
    ///     Also accessed by <see cref="Interpreter"/>
    /// </remarks>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="input"/> is null
    /// </exception>
    internal OldLexer(Interpreter interpreter, string input)
    {
        ArgumentNullException.ThrowIfNull(input);
        f_Interpreter = interpreter;
        f_NewLineChar = MM_DetermineNLChar(input);
        f_Source = input;
        f_SourceMarker = new Marker(-1, new(1, 1), new(0, 0));
        MM_GetChar();
    }

    #endregion

    #region fields

    private readonly Interpreter f_Interpreter;

    private readonly char f_NewLineChar;
    private readonly string f_Source;
    private Marker f_SourceMarker; // current position in source string
    private char f_LastChar;

    private Marker f_TokenMarker = default;
    private string f_Identifier = "";
    private Value f_Value = default;

    #endregion

    #region properties

    /// <summary>Token marker</summary>
    public Marker TokenMarker => f_TokenMarker;
    
    /// <summary>Last encountered identifier</summary>
    public string Identifier => f_Identifier;

    /// <summary>Last number or string</summary>
    public Value Value => f_Value;

    #endregion

    #region private methods

    private static char MM_DetermineNLChar(string? input)
    {
        int lf = 0;
        int cr = 0;
        if (input is not null)
        {
            foreach (char c in input)
            {
                if (c == '\n')
                    ++lf;
                else if (c == '\r')
                    ++cr;
            }
        }
        return (cr > lf) ? '\r' : '\n';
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

    private char MM_GetChar()
    {
        f_SourceMarker.Prev = f_SourceMarker.Curr;
        
        f_SourceMarker.Curr = new(f_SourceMarker.Curr.Line, f_SourceMarker.Curr.Column + 1);
        ++f_SourceMarker.Pointer;

        if (f_SourceMarker.Pointer >= f_Source.Length)
            return f_LastChar = (char)0;

        f_LastChar = f_Source[f_SourceMarker.Pointer];
        if (f_LastChar == f_NewLineChar)
            f_SourceMarker.Curr = new(f_SourceMarker.Curr.Line + 1, 1);
        return f_LastChar;
    }

    private string MM_ExtractString()
    {
        StringBuilder sb = new();
        while (true)
        {
            var refPnt = f_SourceMarker.Curr;
            if (MM_GetChar() == '"') break;
            if (f_LastChar == '\\')
            {

                var cc = char.ToLower(MM_GetChar());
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
                    var digits = cc switch
                    {
                        'x' => 2,
                        'u' => 4,
                        _ => throw new BasicException("Unrecognized escape sequence.", refPnt)
                    };
                    char c = '\0';
                    for (int i = 0; i < digits; ++i)
                    {
                        cc = MM_GetChar();
                        c <<= 4;
                        if (cc >= '0' && cc <= '9')
                            c |= (char)(cc - '0');
                        else if (cc >= 'A' && cc <= 'F')
                            c |= (char)(10 + (cc - 'A'));
                        else if (cc >= 'a' && cc <= 'f')
                            c |= (char)(10 + (cc - 'a'));
                        else
                            throw new BasicException($"Invalid {digits * 4}-bit character value.", refPnt);
                    }
                    sb.Append(c);
                }
            }
            else
            {
                sb.Append(f_LastChar);
            }
        }
        return sb.ToString();
    }

    #endregion

    #region methods

    public void GoTo(Marker marker)
    {
        f_SourceMarker = marker;
    }

    public OldToken GetToken()
    {
        var prevCoords = f_SourceMarker.Prev;
        var lastCoords = f_SourceMarker.Curr;

        // skip white chars
        while (f_LastChar <= ' ' && f_LastChar != '\0' && f_LastChar != f_NewLineChar)
        {
            prevCoords = f_SourceMarker.Prev;
            MM_GetChar();
        }

        f_TokenMarker = f_SourceMarker;

        if (f_LastChar.IsLetterOrUnderscore())
        {
            f_Identifier = f_LastChar.ToString();
            while (MM_GetChar().IsLetterDigitOrUnderscore())
                f_Identifier += f_LastChar;

            if (f_Interpreter.Commands.Exists(f_Identifier))
                return new(OldTokenType.Command, prevCoords, f_Identifier);

            switch (f_Identifier.ToUpper())
            {
                case "IF":
                    return new(OldTokenType.If, prevCoords, f_Identifier);
                case "ENDIF":
                    return new(OldTokenType.EndIf, prevCoords, f_Identifier);
                case "THEN":
                    return new(OldTokenType.Then, prevCoords, f_Identifier);
                case "ELSE":
                    return new(OldTokenType.Else, prevCoords, f_Identifier);
                case "FOR":
                    return new(OldTokenType.For, prevCoords, f_Identifier);
                case "TO":
                    return new(OldTokenType.To, prevCoords, f_Identifier);
                case "NEXT":
                    return new(OldTokenType.Next, prevCoords, f_Identifier);
                case "GOTO":
                    return new(OldTokenType.Goto, prevCoords, f_Identifier);
                case "LET":
                    return new(OldTokenType.Let, prevCoords, f_Identifier);
                case "GOSUB":
                    return new(OldTokenType.Gosub, prevCoords, f_Identifier);
                case "RETURN":
                    return new(OldTokenType.Return, prevCoords, f_Identifier);
                case "END":
                    return new(OldTokenType.End, prevCoords, f_Identifier);
                case "OR":
                    return new(OldTokenType.Or, prevCoords, f_Identifier);
                case "AND":
                    return new(OldTokenType.And, prevCoords, f_Identifier);
                case "NOT":
                    return new(OldTokenType.Not, prevCoords, f_Identifier);
                case "REM":
                    while (f_LastChar != f_NewLineChar && f_LastChar != '\0')
                        MM_GetChar();
                    MM_GetChar();
                    return GetToken();
                default:
                    return new(OldTokenType.Identifier, prevCoords, f_Identifier);
            }
        }

        if (f_LastChar.IsDigit())
        {
            StringBuilder sb = new();
            while (true)
            {
                sb.Append(f_LastChar);
                MM_GetChar();
                if (f_LastChar.IsLetterDigitOrUnderscore())
                    continue;
                if (f_LastChar == '.')
                    continue;
                break;
            }

            if (!MM_TryParseReal(sb.ToString(), out var value))
                throw new BasicException($"\"{sb}\" is not a valid number.", prevCoords);
            f_Value = value;
            return new(OldTokenType.Value, prevCoords, sb.ToString());
        }

        OldTokenType tok = OldTokenType.Unknown;
        if (f_LastChar == f_NewLineChar)
        {
            tok = OldTokenType.NewLine;
        }
        else
        {
            switch (f_LastChar)
            {
                case ':': tok = OldTokenType.Colon; break;
                case ';': tok = OldTokenType.Semicolon; break;
                case ',': tok = OldTokenType.Comma; break;
                case '=': tok = OldTokenType.Equal; break;
                case '+': tok = OldTokenType.Plus; break;
                case '-': tok = OldTokenType.Minus; break;
                case '/': tok = OldTokenType.Slash; break;
                case '*': tok = OldTokenType.Asterisk; break;
                case '^': tok = OldTokenType.Caret; break;
                case '(': tok = OldTokenType.LParen; break;
                case ')': tok = OldTokenType.RParen; break;
                case '\'':
                    // skip comment until new line
                    while (f_LastChar != f_NewLineChar) MM_GetChar();
                    MM_GetChar();
                    return GetToken();
                case '<':
                    MM_GetChar();
                    if (f_LastChar == '>') tok = OldTokenType.NotEqual;
                    else if (f_LastChar == '=') tok = OldTokenType.LessEqual;
                    else return new(OldTokenType.Less, lastCoords, "<");
                    break;
                case '>':
                    MM_GetChar();
                    if (f_LastChar == '=') tok = OldTokenType.MoreEqual;
                    else return new(OldTokenType.More, lastCoords, ">");
                    break;
                case '"':
                    f_Value = new Value(MM_ExtractString());
                    tok = OldTokenType.Value;
                    break;
                case (char)0:
                    return new(OldTokenType.EOF, prevCoords, "");
            }
        }

        MM_GetChar();
        return new(tok, lastCoords, f_LastChar.ToString());
    }

    #endregion
}

