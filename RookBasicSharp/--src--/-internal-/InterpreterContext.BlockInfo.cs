using System;

namespace RookBasicSharp;

internal partial class InterpreterContext
{
    /// <summary>Represents information about a block of code</summary>
    /// <param name="type">Block type</param>
    /// <param name="beg">Point where the block begins</param>
    /// <param name="end">Point where the block ends</param>
    private readonly struct BlockInfo(TokenType type, LineColumnCoord beg, LineColumnCoord end)
    {
        /// <summary>Block type</summary>
        public TokenType Type { get; } = type;

        /// <summary>Point where the block begins</summary>
        public LineColumnCoord Beg { get; } = beg;

        /// <summary>Point where the block ends</summary>
        public LineColumnCoord End { get; } = end;
    }
}