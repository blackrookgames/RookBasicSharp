using System;
using System.Collections.Generic;

namespace RookBasicSharp;

/// <summary>Represents string operators</summary>
internal class StringOperators : ValueOperators
{
    #region ValueOperators

    #region binary

    public override Value BinaryAdd(Value a, Value b)
    {
        if (b.Type == ValueType.String || b.Type == ValueType.Real)
            return new($"{a}{b}");
        throw PP_BadBinaryAdd(a, b);
    }
        
    public override Value BinaryMultiply(Value a, Value b)
    {
        if (b.Type == ValueType.Real)
            return PP_RepeatString(a.ToString(), b.AsReal());
        throw PP_BadBinaryMultiply(a, b);
    }
        
    public override bool BinaryEqual(Value a, Value b)
    {
        if (b.Type == ValueType.String || b.Type == ValueType.Real)
            return a.ToString() == b.ToString();
        return false;
    }
        
    public override int BinaryCompare(Value a, Value b)
    {
        if (b.Type == ValueType.String || b.Type == ValueType.Real)
            return a.ToString().CompareTo(b.ToString());
        throw PP_BadBinaryCompare(a, b);
    }

    #endregion

    #region misc

    public override string ToString(Value input)
    {
        return input.AsString().ToString();
    }

    public override Value Convert(Value input, ValueType outputType)
    {
        if (outputType == ValueType.Real)
        {
            if (Value.TryParseReal(input.ToString(), out var output)) return output;
            throw new BasicException($"\"{input}\" is not a valid number.");
        }
        if (outputType == input.Type)
        {
            return input;
        }
        throw PP_BadConvert(input, outputType);
    }

    public override Value Length(Value input) =>
        new(input.AsString().Length);

    public override Value DimLength(Value input, int index)
    {
        BasicException.AssertIndexRange(index, input.Dims - 1);
        return new(input.AsString().Length);
    }

    public override Value GetIndex(Value input, IReadOnlyList<Value> indexes)
    {
        try
        {
            PP_AssertDimMatch(input, indexes.Count);
            var str = input.AsString();
            var i = CmdFuncUtil.ConvertToInt(indexes[0]);
            BasicException.AssertIndexRange(i, str.Length - 1);
            return new(str[i].ToString());
        }
        catch when (indexes is null)
        { throw new ArgumentNullException(nameof(indexes)); }
    }

    #endregion

    #endregion
}