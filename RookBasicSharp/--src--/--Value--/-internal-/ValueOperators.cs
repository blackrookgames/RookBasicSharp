using System.Collections.Generic;
using System.Text;

namespace RookBasicSharp;

/// <summary>Represents value operators</summary>
internal abstract class ValueOperators
{
    #region protected methods 1

    #region unary

    protected static BasicException PP_BadUnary(string desc, Value input) =>
        new($"Cannot perform {desc} operation on {input.Type}.");

    protected static BasicException PP_BadUnaryPlus(Value input) =>
        PP_BadUnary("unary plus", input);

    protected static BasicException PP_BadUnaryMinus(Value input) =>
        PP_BadUnary("arithmetic negation", input);

    protected static BasicException PP_BadUnaryNot(Value input) =>
        PP_BadUnary("logical negation", input);

    #endregion

    #region binary

    protected static BasicException PP_BadBinary(string desc, Value a, Value b) =>
        new($"Cannot perform {desc} operation between {a.Type} and {b.Type}.");

    protected static BasicException PP_BadBinaryAdd(Value a, Value b) =>
        PP_BadBinary("addition", a, b);
        
    protected static BasicException PP_BadBinarySubtract(Value a, Value b) =>
        PP_BadBinary("subtraction", a, b);
        
    protected static BasicException PP_BadBinaryMultiply(Value a, Value b) =>
        PP_BadBinary("multiplication", a, b);
        
    protected static BasicException PP_BadBinaryDivide(Value a, Value b) =>
        PP_BadBinary("division", a, b);
        
    protected static BasicException PP_BadBinaryModulo(Value a, Value b) =>
        PP_BadBinary("modulo", a, b);
        
    protected static BasicException PP_BadBinaryPower(Value a, Value b) =>
        PP_BadBinary("power", a, b);
        
    protected static BasicException PP_BadBinaryCompare(Value a, Value b) =>
        PP_BadBinary("comparison", a, b);
        
    protected static BasicException PP_BadBinaryAnd(Value a, Value b) =>
        PP_BadBinary("logical AND", a, b);
        
    protected static BasicException PP_BadBinaryOr(Value a, Value b) =>
        PP_BadBinary("logical OR", a, b);

    #endregion

    #region misc

    protected static BasicException PP_BadConvert(Value input, ValueType outputType) =>
        new($"Cannot convert {input.Type} to {outputType}.");

    protected static BasicException PP_BadLength(Value input) =>
        PP_BadUnary("length", input);

    protected static BasicException PP_BadDimLength(Value input) =>
        PP_BadUnary("dimensional-length", input);

    protected static BasicException PP_BadLast(Value input) =>
        PP_BadUnary("last-index", input);

    protected static BasicException PP_BadIndex(Value input, IReadOnlyList<Value> indexes) =>
        PP_BadUnary("index", input);

    protected static BasicException PP_BadGetIndex(Value input, IReadOnlyList<Value> indexes) =>
        PP_BadUnary("get-index", input);

    #endregion

    #endregion

    #region protected methods 2

    protected static Value PP_RepeatString(string s, decimal count)
    {
        StringBuilder sb = new();
        while (count-- > 0) sb.Append(s);
        return new(sb.ToString());
    }

    protected static void PP_AssertDimMatch(Value input, int dimsGiven)
    {
        if (dimsGiven == input.Dims) return;
        throw new BasicException("Dimensional mismatch.");
    }

    #endregion

    #region abstract

    #region unary

    public virtual Value UnaryPlus(Value input) => 
        throw PP_BadUnaryPlus(input);

    public virtual Value UnaryMinus(Value input) => 
        throw PP_BadUnaryMinus(input);

    public virtual Value UnaryNot(Value input) => 
        throw PP_BadUnaryNot(input);

    #endregion

    #region binary

    public virtual Value BinaryAdd(Value a, Value b) => 
        throw PP_BadBinaryAdd(a, b);
        
    public virtual Value BinarySubtract(Value a, Value b) => 
        throw PP_BadBinarySubtract(a, b);
        
    public virtual Value BinaryMultiply(Value a, Value b) => 
        throw PP_BadBinaryMultiply(a, b);
        
    public virtual Value BinaryDivide(Value a, Value b) => 
        throw PP_BadBinaryDivide(a, b);
        
    public virtual Value BinaryModulo(Value a, Value b) => 
        throw PP_BadBinaryModulo(a, b);
        
    public virtual Value BinaryPower(Value a, Value b) => 
        throw PP_BadBinaryPower(a, b);
        
    public virtual bool BinaryEqual(Value a, Value b) => 
        false;
        
    public virtual int BinaryCompare(Value a, Value b) => 
        throw PP_BadBinaryCompare(a, b);
        
    public virtual bool BinaryAnd(Value a, Value b) => 
        throw PP_BadBinaryAnd(a, b);
        
    public virtual bool BinaryOr(Value a, Value b) => 
        throw PP_BadBinaryOr(a, b);

    #endregion

    #region misc

    public virtual string ToString(Value input) =>
        input.Type.ToString();

    public virtual Value Convert(Value input, ValueType outputType) =>
        throw PP_BadConvert(input, outputType);

    public virtual Value Length(Value input) => 
        throw PP_BadLength(input);

    public virtual Value DimLength(Value input, int index) => 
        throw PP_BadDimLength(input);

    public virtual ValueRef Index(Value input, IReadOnlyList<Value> indexes) => 
        throw PP_BadIndex(input, indexes);
        
    public virtual Value GetIndex(Value input, IReadOnlyList<Value> indexes) => 
        throw PP_BadGetIndex(input, indexes);

    #endregion

    #endregion
}