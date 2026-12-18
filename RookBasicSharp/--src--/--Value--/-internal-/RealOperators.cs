using System;

namespace RookBasicSharp;

/// <summary>Represents number operators</summary>
internal class RealOperators : ValueOperators
{
    #region ValueOperators

    #region unary

    public override Value UnaryPlus(Value input)
    {
        return input;
    }

    public override Value UnaryMinus(Value input)
    {
        return new(-input.AsReal());
    }

    public override Value UnaryNot(Value input)
    {
        return new(input.AsReal() == 0);
    }

    #endregion
    
    #region binary

    public override Value BinaryAdd(Value a, Value b)
    {
        if (b.Type == ValueType.Real)
            return new(a.AsReal() + b.AsReal());
        if (b.Type == ValueType.String)
            return new($"{a}{b}");
        throw PP_BadBinaryAdd(a, b);
    }
        
    public override Value BinarySubtract(Value a, Value b)
    {
        if (b.Type == ValueType.Real)
            return new(a.AsReal() - b.AsReal());
        throw PP_BadBinarySubtract(a, b);
    }
        
    public override Value BinaryMultiply(Value a, Value b)
    {
        if (b.Type == ValueType.Real)
            return new(a.AsReal() * b.AsReal());
        if (b.Type == ValueType.String)
            return PP_RepeatString(b.ToString(), a.AsReal());
        throw PP_BadBinaryMultiply(a, b);
    }
        
    public override Value BinaryDivide(Value a, Value b)
    {
        if (b.Type == ValueType.Real)
            return new(a.AsReal() / b.AsReal());
        throw PP_BadBinaryDivide(a, b);
    }
        
    public override Value BinaryModulo(Value a, Value b)
    {
        if (b.Type == ValueType.Real)
            return new(a.AsReal() % b.AsReal());
        throw PP_BadBinaryModulo(a, b);
    }
        
    public override Value BinaryPower(Value a, Value b)
    {
        if (b.Type == ValueType.Real)
            return new((decimal)Math.Pow((double)a.AsReal(), (double)b.AsReal()));
        throw PP_BadBinaryPower(a, b);
    }
        
    public override bool BinaryEqual(Value a, Value b)
    {
        if (b.Type == ValueType.Real)
            return a.AsReal() == b.AsReal();
        if (b.Type == ValueType.String)
            return a.ToString() == b.ToString();
        return false;
    }
        
    public override int BinaryCompare(Value a, Value b)
    {
        if (b.Type == ValueType.Real)
            return a.AsReal().CompareTo(b.AsReal());
        if (b.Type == ValueType.String)
            return a.ToString().CompareTo(b.ToString());
        throw PP_BadBinaryCompare(a, b);
    }
        
    public override bool BinaryAnd(Value a, Value b)
    {
        if (b.Type == ValueType.Real)
            return a.AsReal() != 0 && b.AsReal() != 0;
        throw PP_BadBinaryAnd(a, b);
    }
        
    public override bool BinaryOr(Value a, Value b)
    {
        if (b.Type == ValueType.Real)
            return a.AsReal() != 0 || b.AsReal() != 0;
        throw PP_BadBinaryOr(a, b);
    }

    #endregion

    #region misc

    public override string ToString(Value input)
    {
        return input.AsReal().ToString();
    }

    public override Value Convert(Value input, ValueType outputType)
    {
        if (outputType == ValueType.String)
            return new(input.AsReal().ToString());
        if (outputType == input.Type)
            return input;
        throw PP_BadConvert(input, outputType);
    }

    #endregion

    #endregion
}