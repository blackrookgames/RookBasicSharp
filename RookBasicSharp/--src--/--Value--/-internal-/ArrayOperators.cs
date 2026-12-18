using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RookBasicSharp;

/// <summary>Represents array operators</summary>
internal abstract class ArrayOperators : ValueOperators
{
    #region ValueOperators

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
        
    public override bool BinaryEqual(Value a, Value b)
    {
        if (a.Type == b.Type && a.Dims == b.Dims)
            return a.Content == b.Content;
        return false;
    }

    #endregion
}