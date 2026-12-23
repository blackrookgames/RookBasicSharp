using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace RookBasicSharp;

/// <summary>Represents 1-D array operators</summary>
internal class Array1Operators : ArrayOperators
{
    #region private methods

    private static (ValueArray1 array, int i) MM_Index(
        Value input, IReadOnlyList<Value> indexes,
        [CallerArgumentExpression(nameof(indexes))] string? indexesParam = null)
    {
        try
        {
            PP_AssertDimMatch(input, indexes.Count);
            var array = input.AsArray();
            var i = CmdFuncUtil.ConvertToInt(indexes[0]);
            BasicException.AssertIndexRange(i, array.Length - 1);
            return (array, i);
        }
        catch when (indexes is null)
        { throw new ArgumentNullException(indexesParam); }
    }

    #endregion

    #region ArrayOperators

    protected override IValueArray PP_AsArray(Value input) =>
        input.AsArray();

    #region misc

    public override ValueRef Index(Value input, IReadOnlyList<Value> indexes)
    {
        (var array, var i) = MM_Index(input, indexes);
        return array.At(i);
    }

    public override Value GetIndex(Value input, IReadOnlyList<Value> indexes)
    {
        (var array, var i) = MM_Index(input, indexes);
        return array[i];
    }

    #endregion
    
    #endregion
}