using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace RookBasicSharp;

/// <summary>Useful utility for developing BASIC commands and functions</summary>
public static class CmdFuncUtil
{
    #region ConvertToInt

    /// <summary>Converts a value to a C# integer</summary>
    /// <param name="input">Input value</param>
    /// <returns>C# integer</returns>
    /// <exception cref="BasicException">
    ///     <paramref name="input"/> could not be converted to a C# integer
    /// </exception>
    public static int ConvertToInt(Value input)
    {
        // Round
        var rawValue = Math.Round(input.AsReal());
        // Cast
        try
        {
            var value = (int)rawValue;
            if (value == rawValue) return value;
        }
        catch { }
        throw new BasicException("Overflow error.");
    }

    #endregion
}