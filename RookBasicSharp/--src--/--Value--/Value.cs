using System;
using System.Collections.Generic;

namespace RookBasicSharp;

/// <summary>Represents a value</summary>
public readonly struct Value
{
    #region init

    /// <summary>Creates a number value from a boolean value</summary>
    /// <param name="boolValue">Boolean value</param>
    public Value(bool boolValue) : this(boolValue ? 1 : 0)
    { }

    /// <summary>Creates a number value</summary>
    /// <param name="number">Number</param>
    public Value(decimal number)
    {
        f_Type = ValueType.Real;
        f_Ops = RealOperators;
        f_Content = number;
    }

    /// <summary>Creates a string value</summary>
    /// <param name="str">String</param>
    public Value(string str)
    {
        ArgumentNullException.ThrowIfNull(str);
        f_Type = ValueType.String;
        f_Ops = StringOperators;
        f_Content = str;
    }

    /// <summary>Creates a one-dimensional number array</summary>
    /// <param name="list">Underlying list</param>
    public Value(List<decimal> list)
    {
        ArgumentNullException.ThrowIfNull(list);
        f_Dims = 1;
        f_Type = ValueType.RealArray;
        f_Ops = RealArrayOperators;
        f_Content = list;
    }

    /// <summary>Creates a one-dimensional string array</summary>
    /// <param name="list">Underlying list</param>
    public Value(List<string> list)
    {
        ArgumentNullException.ThrowIfNull(list);
        f_Dims = 1;
        f_Type = ValueType.StringArray;
        f_Ops = StringArrayOperators;
        f_Content = list;
    }

    /// <summary>Creates a two-dimensional number array</summary>
    /// <param name="array">Underlying C# array</param>
    public Value(decimal[,] array)
    {
        ArgumentNullException.ThrowIfNull(array);
        f_Dims = 2;
        f_Type = ValueType.RealArray;
        f_Ops = RealArrayOperators;
        f_Content = array;
    }

    /// <summary>Creates a two-dimensional string array</summary>
    /// <param name="array">Underlying C# array</param>
    public Value(string[,] array)
    {
        ArgumentNullException.ThrowIfNull(array);
        f_Dims = 2;
        f_Type = ValueType.StringArray;
        f_Ops = StringArrayOperators;
        f_Content = array;
    }

    /// <summary>Creates a three-dimensional number array</summary>
    /// <param name="array">Underlying C# array</param>
    public Value(decimal[,,] array)
    {
        ArgumentNullException.ThrowIfNull(array);
        f_Dims = 3;
        f_Type = ValueType.RealArray;
        f_Ops = RealArrayOperators;
        f_Content = array;
    }

    /// <summary>Creates a three-dimensional string array</summary>
    /// <param name="array">Underlying C# array</param>
    public Value(string[,,] array)
    {
        ArgumentNullException.ThrowIfNull(array);
        f_Dims = 3;
        f_Type = ValueType.StringArray;
        f_Ops = StringArrayOperators;
        f_Content = array;
    }

    /// <summary>Creates a four-dimensional number array</summary>
    /// <param name="array">Underlying C# array</param>
    public Value(decimal[,,,] array)
    {
        ArgumentNullException.ThrowIfNull(array);
        f_Dims = 4;
        f_Type = ValueType.RealArray;
        f_Ops = RealArrayOperators;
        f_Content = array;
    }

    /// <summary>Creates a four-dimensional string array</summary>
    /// <param name="array">Underlying C# array</param>
    public Value(string[,,,] array)
    {
        ArgumentNullException.ThrowIfNull(array);
        f_Dims = 4;
        f_Type = ValueType.StringArray;
        f_Ops = StringArrayOperators;
        f_Content = array;
    }

    #endregion

    #region const

    private static readonly ValueOperators RealOperators = new RealOperators();
    private static readonly ValueOperators StringOperators = new StringOperators();
    private static readonly ValueOperators RealArrayOperators = new RealArrayOperators();
    private static readonly ValueOperators StringArrayOperators = new StringArrayOperators();

    /// <summary>A value of zero</summary>
    public static readonly Value Zero = new(0);

    /// <summary>A value of one</summary>
    public static readonly Value One = new(1);

    #endregion

    #region fields

    private readonly ValueType f_Type;
    private readonly int f_Dims;
    private readonly ValueOperators? f_Ops;
    private readonly object? f_Content;

    #endregion

    #region properties

    /// <summary>Value type</summary>
    public ValueType Type => f_Type;

    /// <summary>
    ///     Number of dimensions; meaningless if <see cref="Type"/> does not equal 
    ///     <see cref="ValueType.RealArray"/> or <see cref="ValueType.StringArray"/>
    /// </summary>
    public int Dims => f_Dims;
    
    /// <summary>Value content</summary>
    public object Content => f_Content ?? decimal.Zero;

    #endregion

    #region private methods

    private void MM_ThrowIfWrongType(ValueType type)
    {
        if (f_Type == type) return;
        throw new BasicException($"Expected a {type} type; got {f_Type}.");
    }

    private void MM_ThrowIfWrongType(ValueType type, int dims)
    {
        MM_ThrowIfWrongType(type);
        if (f_Dims == dims) return;
        throw new BasicException(string.Format(
            "Expected {0} dimension{1}; got {2}.",
            dims, (dims == 1) ? "s" : "", f_Dims));
    }

    private bool MM_ToBool()
    {
        if (f_Content is null) return false;
        if (f_Type != ValueType.Real) return true;
        return ((decimal)f_Content) != decimal.Zero;
    }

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

    /// <summary>Casts the content as a number</summary>
    /// <returns>Numeric value</returns>
    /// <exception cref="BasicException">
    ///     <see cref="Type"/> does not equal <see cref="ValueType.Real"/>
    /// </exception>
    public decimal AsReal()
    {
        MM_ThrowIfWrongType(ValueType.Real);
        return (decimal)(f_Content ?? decimal.Zero);
    }

    /// <summary>Casts the content as a string</summary>
    /// <returns>String</returns>
    /// <exception cref="BasicException">
    ///     <see cref="Type"/> does not equal <see cref="ValueType.String"/>
    /// </exception>
    public string AsString()
    {
        MM_ThrowIfWrongType(ValueType.String);
        return (string)f_Content!;
    }

    /// <summary>Casts the content as a number list</summary>
    /// <returns>Number list</returns>
    /// <exception cref="BasicException">
    ///     <see cref="Type"/> does not equal <see cref="ValueType.RealArray"/>
    ///     <br/>or<br/>
    ///     <see cref="Dims"/> does not equal 1
    /// </exception>
    public List<decimal> AsRealArray()
    {
        MM_ThrowIfWrongType(ValueType.RealArray, 1);
        return (List<decimal>)f_Content!;
    }

    /// <summary>Casts the content as a string list</summary>
    /// <returns>String list</returns>
    /// <exception cref="BasicException">
    ///     <see cref="Type"/> does not equal <see cref="ValueType.StringArray"/>
    ///     <br/>or<br/>
    ///     <see cref="Dims"/> does not equal 1
    /// </exception>
    public List<string> AsStringArray()
    {
        MM_ThrowIfWrongType(ValueType.StringArray, 1);
        return (List<string>)f_Content!;
    }

    /// <summary>Casts the content as a 2-D number array</summary>
    /// <returns>2-D number array</returns>
    /// <exception cref="BasicException">
    ///     <see cref="Type"/> does not equal <see cref="ValueType.RealArray"/>
    ///     <br/>or<br/>
    ///     <see cref="Dims"/> does not equal 2
    /// </exception>
    public decimal[,] AsRealArray2()
    {
        MM_ThrowIfWrongType(ValueType.RealArray, 2);
        return (decimal[,])f_Content!;
    }

    /// <summary>Casts the content as a 2-D string array</summary>
    /// <returns>2-D string array</returns>
    /// <exception cref="BasicException">
    ///     <see cref="Type"/> does not equal <see cref="ValueType.StringArray"/>
    ///     <br/>or<br/>
    ///     <see cref="Dims"/> does not equal 2
    /// </exception>
    public string[,] AsStringArray2()
    {
        MM_ThrowIfWrongType(ValueType.StringArray, 2);
        return (string[,])f_Content!;
    }

    /// <summary>Casts the content as a 3-D number array</summary>
    /// <returns>3-D number array</returns>
    /// <exception cref="BasicException">
    ///     <see cref="Type"/> does not equal <see cref="ValueType.RealArray"/>
    ///     <br/>or<br/>
    ///     <see cref="Dims"/> does not equal 3
    /// </exception>
    public decimal[,,] AsRealArray3()
    {
        MM_ThrowIfWrongType(ValueType.RealArray, 3);
        return (decimal[,,])f_Content!;
    }

    /// <summary>Casts the content as a 3-D string array</summary>
    /// <returns>3-D string array</returns>
    /// <exception cref="BasicException">
    ///     <see cref="Type"/> does not equal <see cref="ValueType.StringArray"/>
    ///     <br/>or<br/>
    ///     <see cref="Dims"/> does not equal 3
    /// </exception>
    public string[,,] AsStringArray3()
    {
        MM_ThrowIfWrongType(ValueType.StringArray, 3);
        return (string[,,])f_Content!;
    }

    /// <summary>Casts the content as a 4-D number array</summary>
    /// <returns>4-D number array</returns>
    /// <exception cref="BasicException">
    ///     <see cref="Type"/> does not equal <see cref="ValueType.RealArray"/>
    ///     <br/>or<br/>
    ///     <see cref="Dims"/> does not equal 4
    /// </exception>
    public decimal[,,,] AsRealArray4()
    {
        MM_ThrowIfWrongType(ValueType.RealArray, 4);
        return (decimal[,,,])f_Content!;
    }

    /// <summary>Casts the content as a 4-D string array</summary>
    /// <returns>4-D string array</returns>
    /// <exception cref="BasicException">
    ///     <see cref="Type"/> does not equal <see cref="ValueType.StringArray"/>
    ///     <br/>or<br/>
    ///     <see cref="Dims"/> does not equal 4
    /// </exception>
    public string[,,,] AsStringArray4()
    {
        MM_ThrowIfWrongType(ValueType.StringArray, 4);
        return (string[,,,])f_Content!;
    }

    /// <summary>Converts the value to the specified target type</summary>
    /// <param name="type">Target type</param>
    /// <returns>Converted value</returns>
    /// <exception cref="BasicException">
    ///     Failed to convert value to the target type
    /// </exception>
    public Value Convert(ValueType type)
    {
        if (f_Type == type) return this;
        return (f_Ops ?? RealOperators).Convert(this, type);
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
    public Value UnaryOp(OldTokenType tok)
    {
        var ops = f_Ops ?? RealOperators;
        return tok switch
        {
            OldTokenType.Plus => ops.UnaryPlus(this),
            OldTokenType.Minus => ops.UnaryMinus(this),
            OldTokenType.Not => ops.UnaryNot(this),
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
    public Value BinOp(Value other, OldTokenType tok)
    {
        var ops = f_Ops ?? RealOperators;
        return tok switch
        {
            OldTokenType.Plus => ops.BinaryAdd(this, other),
            OldTokenType.Minus => ops.BinarySubtract(this, other),
            OldTokenType.Asterisk => ops.BinaryMultiply(this, other),
            OldTokenType.Slash => ops.BinaryDivide(this, other),
            OldTokenType.Caret => ops.BinaryPower(this, other),
            OldTokenType.Equal => new(ops.BinaryEqual(this, other)),
            OldTokenType.NotEqual => new(!ops.BinaryEqual(this, other)),
            OldTokenType.Less => new(ops.BinaryCompare(this, other) < 0),
            OldTokenType.More => new(ops.BinaryCompare(this, other) > 0),
            OldTokenType.LessEqual => new(ops.BinaryCompare(this, other) <= 0),
            OldTokenType.MoreEqual => new(ops.BinaryCompare(this, other) >= 0),
            OldTokenType.And => new(ops.BinaryAnd(this, other)),
            OldTokenType.Or => new(ops.BinaryOr(this, other)),
            _ => throw new ArgumentException("Unknown binary operator.", nameof(tok)),
        };
    }

    #endregion

    #region operators

    /// <summary>Cast from <see cref="bool"/></summary>
    /// <param name="input">Input value</param>
    public static explicit operator Value(bool input) => new(input);

    /// <summary>Cast to <see cref="bool"/></summary>
    /// <param name="input">Input value</param>
    public static explicit operator bool(Value input) => input.MM_ToBool();

    #endregion

    #region object

    /// <summary>Creates a C# string representation of the value</summary>
    /// <returns>Created C# string</returns>
    public override string ToString()
    {
        var ops = f_Ops ?? RealOperators;
        return ops.ToString(this);
    }

    #endregion
}