using System;
using System.Collections.Generic;

namespace RookBasicSharp;

internal partial class InterpreterContext
{
    /// <summary>Represents source of part 1 of a scope definition</summary>
    private class ScopeDef1Src
    {
        #region properties
        
        public LineColumnCoord Def { get; set; }
        public LineColumnCoord Entry { get; set; }
        public LineColumnCoord Exit { get; set; }
        
        public Dictionary<CaselessString, LineColumnCoord> LocalConsts { get; } = [];
        public LocalVarsSrc LocalVars { get; } = [];
        public Dictionary<LineColumnCoord, BlockInfo> Blocks { get; } = [];
        public Dictionary<CallableHeader, ScopeDef1Src> Nested { get; } = [];

        public QuickStack<Token> ExtractionStack { get; } = new();

        #endregion

        #region methods

        public void AssertExtractionStackEmpty()
        {
            if (ExtractionStack.Count == 0) return;
            var token = ExtractionStack.Current!;
            if (token.Type == TokenType.If)
                throw new BasicException("IF without ENDIF.");
            if (token.Type == TokenType.Else)
                throw new BasicException("ELSE without ENDIF.");
            if (token.Type == TokenType.ElseIf)
                throw new BasicException("ELSEIF without ENDIF.");
            if (token.Type == TokenType.For)
                throw new BasicException("FOR without NEXT.");
            if (token.Type == TokenType.While)
                throw new BasicException("WHILE without WEND.");
            throw BasicException.Unexpected(token);
        }

        #endregion
    }
}