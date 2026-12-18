using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;

namespace RookBasicSharp;

/// <summary>Represents 3-D array operators</summary>
internal class Array3Operators : ArrayOperators
{
    #region private methods

    private static (ValueArray3 array, int i0, int i1, int i2) MM_Index(
        Value input, IReadOnlyList<Value> indexes,
        [CallerArgumentExpression(nameof(indexes))] string? indexesParam = null)
    {
        try
        {
            PP_AssertDimMatch(input, indexes.Count);
            var array = input.AsArray3();
            var i0 = OperatorUtil.ConvertToInt(indexes[0]);
            var i1 = OperatorUtil.ConvertToInt(indexes[1]);
            var i2 = OperatorUtil.ConvertToInt(indexes[2]);
            PP_AssertIndexInRange(i0, array.Dim0 - 1);
            PP_AssertIndexInRange(i1, array.Dim1 - 1);
            PP_AssertIndexInRange(i2, array.Dim2 - 1);
            return (array, i0, i1, i2);
        }
        catch when (indexes is null)
        { throw new ArgumentNullException(indexesParam); }
    }

    #endregion

    #region ValueOperators

    public override ValueRef Index(Value input, IReadOnlyList<Value> indexes)
    {
        (var array, var i0, var i1, var i2) = MM_Index(input, indexes);
        return array.At(i0, i1, i2);
    }
    
    public override Value GetIndex(Value input, IReadOnlyList<Value> indexes)
    {
        (var array, var i0, var i1, var i2) = MM_Index(input, indexes);
        return array[i0, i1, i2];
    }

    #endregion
}