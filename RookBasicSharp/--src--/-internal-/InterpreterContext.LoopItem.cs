using System;

namespace RookBasicSharp;

internal partial class InterpreterContext
{
    private readonly struct LoopItem
    {
        #region init

        private LoopItem(TokenType type,
            LineColumnCoord blockBeg, LineColumnCoord blockEnd,
            string varName, Value to, Value step)
        {
            Type = type;
            BlockBeg = blockBeg;
            BlockEnd = blockEnd;
            VarName = varName;
            To = to;
            Step = step;
        }

        /// <summary>Creates a FOR loop item</summary>
        /// <param name="blockBeg">Block beginning</param>
        /// <param name="blockEnd">Block end</param>
        /// <param name="varName">Variable name (meaningless if not FOR loop)</param>
        /// <param name="to">Max (or min) value (meaningless if not FOR loop)</param>
        /// <param name="step">Increment value (meaningless if not FOR loop)</param>
        /// <returns>Created loop item</returns>
        public static LoopItem For(LineColumnCoord blockBeg, LineColumnCoord blockEnd,
            string varName, Value to, Value step)
        {
            return new(TokenType.For, blockBeg, blockEnd, varName, to, step);
        }

        /// <summary>Creates a WHILE loop item</summary>
        /// <param name="blockBeg">Block beginning</param>
        /// <param name="blockEnd">Block end</param>
        /// <returns>Created loop item</returns>
        public static LoopItem While(LineColumnCoord blockBeg, LineColumnCoord blockEnd)
        {
            return new(TokenType.While, blockBeg, blockEnd, "", default, default);
        }

        #endregion

        #region properties

        /// <summary>Loop type</summary>
        public TokenType Type { get; } 

        /// <summary>Block beginning</summary>
        public LineColumnCoord BlockBeg { get; }

        /// <summary>Block end</summary>
        public LineColumnCoord BlockEnd { get; }

        /// <summary>Variable name (meaningless if not FOR loop)</summary>
        public string VarName { get; }
        
        /// <summary>Max (or min) value (meaningless if not FOR loop)</summary>
        public Value To { get; }
        
        /// <summary>Increment value (meaningless if not FOR loop)</summary>
        public Value Step { get; }

        #endregion
    }
}