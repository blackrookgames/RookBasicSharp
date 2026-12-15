using System;
using System.Collections.Generic;
using System.Text;

namespace RookBasicSharp;

/// <summary>Represents array operators</summary>
internal abstract class ArrayOperators<TItem> : ValueOperators
{
    #region abstract

    protected abstract string PP_ToString(TItem contentItem);

    #endregion

    #region ValueOperators

    public override string ToString(Value input)
    {
        StringBuilder sb = new();
        bool notFirst = false;
        foreach (var item in (IEnumerable<TItem>)input.Content)
        {
            if (notFirst)
                sb.Append(", ");
            else
                notFirst = true;
            PP_ToString(item);
        }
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