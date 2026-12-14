using System;

namespace RookBasicSharp;

/// <summary>Represents a value type</summary>
public enum ValueType
{
    /// <summary>Numeric value</summary>
    Real,
    /// <summary>f_String value</summary>
    String
}

/// <summary>Represents a value</summary>
public readonly struct Value
{
    #region init

    public Value(decimal real)
    {
        f_Type = ValueType.Real;
        f_Real = real;
    }

    public Value(string str)
    {
        ArgumentNullException.ThrowIfNull(str);
        f_Type = ValueType.String;
        f_String = str;
    }

    #endregion

    #region const

    /// <summary>A value of zero</summary>
    public static readonly Value Zero = new(0);

    #endregion

    #region fields

    private readonly ValueType f_Type;
    private readonly decimal f_Real;
    private readonly string? f_String;

    #endregion

    #region properties

    /// <summary>Value type</summary>
    public ValueType Type => f_Type;

    /// <summary>Numeric value; meaningless if <see cref="Type"/> == <see cref="ValueType.String"/></summary>
    public decimal Real => f_Real;
    
    /// <summary>f_String value; meaningless if <see cref="Type"/> == <see cref="ValueType.Real"/></summary>
    public string String => (f_String is null) ? "" : f_String;

    #endregion

    #region methods

    /// <summary>Attempts to parse a string as a numeric value</summary>
    /// <param name="s">Input string</param>
    /// <param name="result">Numeric value</param>
    /// <returns>Whether or not successful</returns>
    public static bool TryParseReal(string? s, out Value result)
    {
        if (s is not null)
        {
            if (decimal.TryParse(s, 
                System.Globalization.NumberStyles.Float, 
                System.Globalization.CultureInfo.InvariantCulture, 
                out var d))
            {
                result = new(d);
                return true;
            }
        }
        result = default;
        return false;
    }

    /// <summary>Converts the value to the specified target type</summary>
    /// <param name="type">Target type</param>
    /// <returns>Converted value</returns>
    /// <exception cref="BasicException">
    ///     Failed to convert value to the target type
    /// </exception>
    public Value Convert(ValueType type)
    {
        if (f_Type != type)
        {
            if (type == ValueType.Real)
            {
                if (TryParseReal(f_String, out var result)) return result;
                throw new BasicException($"\"{f_String}\" is not a valid number.");
            }
            return new(f_Real.ToString());
        }
        return this;
    }

    /// <summary>Performs a unary operation</summary>
    /// <param name="tok">Operator</param>
    /// <returns>Operation result</returns>
    /// <exception cref="BasicException">
    ///     The current value is a string
    /// </exception>
    /// <exception cref="ArgumentException">
    ///     <paramref name="tok"/> does not indicate a valid unary operator
    /// </exception>
    public Value UnaryOp(TokenType tok)
    {
        if (f_Type != ValueType.Real)
            throw new BasicException("Can only do unary operations on numbers.");
        return tok switch
        {
            TokenType.Plus => this,
            TokenType.Minus => new Value(-f_Real),
            TokenType.Not => new Value(f_Real == 0 ? 1 : 0),
            _ => throw new ArgumentException("Unknown unary operator.", nameof(tok)),
        };
    }

    /// <summary>Performs a binary operation</summary>
    /// <param name="other">Other value</param>
    /// <param name="tok">Operator</param>
    /// <returns>Operation result</returns>
    /// <exception cref="BasicException">
    ///     Given operation cannot be performed on strings
    /// </exception>
    /// <exception cref="ArgumentException">
    ///     <paramref name="tok"/> does not indicate a valid binary operator
    /// </exception>
    public Value BinOp(Value other, TokenType tok)
    {
        Value a = this;
        // Make values compatible
        if (a.f_Type != other.f_Type)
        {
            a = a.Convert(ValueType.String);
            other = other.Convert(ValueType.String);
        }
        // Perform operation
        static BasicException notOnStrings() =>
            new("Cannot perform operation on strings.");
        switch (tok)
        {
            case TokenType.Plus:
                if (a.f_Type == ValueType.Real)
                    return new Value(a.f_Real + other.f_Real);
                return new Value(a.f_String + other.f_String);
            case TokenType.Equal:
                if (a.f_Type == ValueType.Real)
                    return new Value(a.f_Real == other.f_Real ? 1 : 0);
                return new Value(a.f_String == other.f_String ? 1 : 0);
            case TokenType.NotEqual:
                if (a.f_Type == ValueType.Real)
                    return new Value(a.f_Real == other.f_Real ? 0 : 1);
                return new Value(a.f_String == other.f_String ? 0 : 1);
            case TokenType.Minus:
                if (a.f_Type != ValueType.Real) throw notOnStrings();
                return new Value(a.f_Real - other.f_Real);
            case TokenType.Asterisk:
                if (a.f_Type != ValueType.Real) throw notOnStrings();
                return new Value(a.f_Real * other.f_Real);
            case TokenType.Slash:
                if (a.f_Type != ValueType.Real) throw notOnStrings();
                return new Value(a.f_Real / other.f_Real);
            case TokenType.Caret:
                if (a.f_Type != ValueType.Real) throw notOnStrings();
                return new Value((decimal)Math.Pow((double)a.f_Real, (double)other.f_Real));
            case TokenType.Less:
                if (a.f_Type != ValueType.Real) throw notOnStrings();
                return new Value(a.f_Real < other.f_Real ? 1 : 0);
            case TokenType.More:
                if (a.f_Type != ValueType.Real) throw notOnStrings();
                return new Value(a.f_Real > other.f_Real ? 1 : 0);
            case TokenType.LessEqual:
                if (a.f_Type != ValueType.Real) throw notOnStrings();
                return new Value(a.f_Real <= other.f_Real ? 1 : 0);
            case TokenType.MoreEqual:
                if (a.f_Type != ValueType.Real) throw notOnStrings();
                return new Value(a.f_Real >= other.f_Real ? 1 : 0);
            case TokenType.And:
                if (a.f_Type != ValueType.Real) throw notOnStrings();
                return new Value((a.f_Real != 0) && (other.f_Real != 0) ? 1 : 0);
            case TokenType.Or:
                if (a.f_Type != ValueType.Real) throw notOnStrings();
                return new Value((a.f_Real != 0) || (other.f_Real != 0) ? 1 : 0);
            default:
                throw new ArgumentException("Unknown binary operator.", nameof(tok));
        }
    }

    #endregion

    #region object

    /// <summary>Creates a C# string representation of the value</summary>
    /// <returns>Created C# string</returns>
    public override string ToString()
    {
        if (f_Type == ValueType.Real)
            return f_Real.ToString();
        return $"{f_String}";
    }

    #endregion
}