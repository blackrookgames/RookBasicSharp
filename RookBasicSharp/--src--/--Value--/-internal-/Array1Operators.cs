using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;

namespace RookBasicSharp;

/// <summary>Represents 1-D array operators</summary>
internal class Array1Operators : ArrayOperators
{
    #region private methods

    private static (List<Value> array, int i) MM_Index(
        Value input, IReadOnlyList<Value> indexes,
        [CallerArgumentExpression(nameof(indexes))] string? indexesParam = null)
    {
        try
        {
            PP_AssertDimMatch(input, indexes.Count);
            var array = input.AsArray();
            var i = OperatorUtil.ConvertToInt(indexes[0]);
            PP_AssertIndexInRange(i, array.Count - 1);
            return (array, i);
        }
        catch when (indexes is null)
        { throw new ArgumentNullException(indexesParam); }
    }

    #endregion

    #region ValueOperators

    public override Value GetIndex(Value input, IReadOnlyList<Value> indexes)
    {
        (var array, var i) = MM_Index(input, indexes);
        return array[i];
    }

    public override void SetIndex(Value input, IReadOnlyList<Value> indexes, Value value)
    {
        (var array, var i) = MM_Index(input, indexes);
        array[i] = value;
    }
    
    #endregion
}