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

    private static (ValueArray4 array, int i0, int i1, int i2, int i3) MM_Index(
        Value input, IReadOnlyList<Value> indexes,
        [CallerArgumentExpression(nameof(indexes))] string? indexesParam = null)
    {
        try
        {
            PP_AssertDimMatch(input, indexes.Count);
            var array = input.AsArray4();
            var i0 = CmdFuncUtil.ConvertToInt(indexes[0]);
            var i1 = CmdFuncUtil.ConvertToInt(indexes[1]);
            var i2 = CmdFuncUtil.ConvertToInt(indexes[2]);
            var i3 = CmdFuncUtil.ConvertToInt(indexes[3]);
            BasicException.AssertIndexRange(i0, array.Dim0 - 1);
            BasicException.AssertIndexRange(i1, array.Dim1 - 1);
            BasicException.AssertIndexRange(i2, array.Dim2 - 1);
            BasicException.AssertIndexRange(i3, array.Dim3 - 1);
            return (array, i0, i1, i2, i3);
        }
        catch when (indexes is null)
        { throw new ArgumentNullException(indexesParam); }
    }

    #endregion

    #region ArrayOperators

    protected override IValueArray PP_AsArray(Value input) =>
        input.AsArray4();

    #region misc

    public override ValueRef Index(Value input, IReadOnlyList<Value> indexes)
    {
        (var array, var i0, var i1, var i2, var i3) = MM_Index(input, indexes);
        return array.At(i0, i1, i2, i3);
    }
    
    public override Value GetIndex(Value input, IReadOnlyList<Value> indexes)
    {
        (var array, var i0, var i1, var i2, var i3) = MM_Index(input, indexes);
        return array[i0, i1, i2, i3];
    }

    #endregion

    #endregion
}