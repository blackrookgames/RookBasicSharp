using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;

namespace RookBasicSharp;

/// <summary>Represents 4-D array operators</summary>
internal class Array4Operators : ArrayOperators
{
    #region private methods

    private static (Value[,,,] array, int i0, int i1, int i2, int i3) MM_Index(
        Value input, IReadOnlyList<Value> indexes,
        [CallerArgumentExpression(nameof(indexes))] string? indexesParam = null)
    {
        try
        {
            PP_AssertDimMatch(input, indexes.Count);
            var array = input.AsArray4();
            var i0 = OperatorUtil.ConvertToInt(indexes[0]);
            var i1 = OperatorUtil.ConvertToInt(indexes[1]);
            var i2 = OperatorUtil.ConvertToInt(indexes[2]);
            var i3 = OperatorUtil.ConvertToInt(indexes[3]);
            PP_AssertIndexInRange(i0, array.GetLength(0) - 1);
            PP_AssertIndexInRange(i1, array.GetLength(1) - 1);
            PP_AssertIndexInRange(i2, array.GetLength(2) - 1);
            PP_AssertIndexInRange(i3, array.GetLength(3) - 1);
            return (array, i0, i1, i2, i3);
        }
        catch when (indexes is null)
        { throw new ArgumentNullException(indexesParam); }
    }

    #endregion

    #region ValueOperators

    public override Value GetIndex(Value input, IReadOnlyList<Value> indexes)
    {
        (var array, var i0, var i1, var i2, var i3) = MM_Index(input, indexes);
        return array[i0, i1, i2, i3];
    }

    public override void SetIndex(Value input, IReadOnlyList<Value> indexes, Value value)
    {
        (var array, var i0, var i1, var i2, var i3) = MM_Index(input, indexes);
        array[i0, i1, i2, i3] = value;
    }
    
    #endregion
}