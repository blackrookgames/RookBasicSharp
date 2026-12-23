using System;
using System.Collections.Generic;
using System.Text;

namespace RookBasicSharp;

/// <summary>Represents array operators</summary>
internal abstract class ArrayOperators : ValueOperators
{
    #region abstract

    protected abstract IValueArray PP_AsArray(Value input);

    #endregion

    #region ValueOperators

    #region binary

    public override bool BinaryEqual(Value a, Value b)
    {
        if (a.Type == b.Type && a.Dims == b.Dims)
            return a.Content == b.Content;
        return false;
    }

    #endregion

    #region misc

    public override string ToString(Value input)
    {
        HashSet<Value> arrays = [];
        StringBuilder sb = new();
        void writeValue(Value value)
        {
            if (value.Type == ValueType.Array)
            {
                if (arrays.Add(value))
                {
                    bool notFirst = false;
                    sb.Append("{ ");
                    foreach (var item in (IEnumerable<Value>)input.Content)
                    {
                        if (notFirst)
                            sb.Append(", ");
                        else
                            notFirst = true;
                        writeValue(item);
                    }
                    sb.Append(" }");
                }
                else
                {
                    sb.Append("ARRAY");
                }
            }
            else
            {
                value.ToString();
            }
        }
        writeValue(input);
        return sb.ToString();
    }

    public override Value Convert(Value input, ValueType outputType)
    {
        if (outputType == input.Type)
            return input;
        throw PP_BadConvert(input, outputType);
    }
    
    public override Value Length(Value input) =>
        new(PP_AsArray(input).Length);

    public override Value DimLength(Value input, int index)
    {
        BasicException.AssertIndexRange(index, input.Dims - 1);
        return new(PP_AsArray(input).GetDimSize(index));
    }

    #endregion
    
    #endregion
}