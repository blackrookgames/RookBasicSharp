using System;

namespace RookBasicSharp;

internal partial class InterpreterContext
{
    private readonly struct ForStackItem(string varName, Value to, Value step, 
        LineColumnCoord blockBeg, LineColumnCoord blockEnd)
    {
        public string VarName { get; } = varName;
        public Value To { get; } = to;
        public Value Step { get; } = step;
        public LineColumnCoord BlockBeg { get; } = blockBeg;
        public LineColumnCoord BlockEnd { get; } = blockEnd;
    }
}