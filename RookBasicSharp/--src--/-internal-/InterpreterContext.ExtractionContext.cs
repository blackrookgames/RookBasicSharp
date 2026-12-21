using System;

namespace RookBasicSharp;

internal partial class InterpreterContext
{
    private class ExtractionContext
    {
        #region init
        
        /// <summary>Initializer for <see cref="ExtractionContext"/></summary>
        /// <param name="lexer">Lexical analyzer</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="lexer"/> is null
        /// </exception>
        public ExtractionContext(Lexer lexer)
        {
            ArgumentNullException.ThrowIfNull(lexer);
            Lexer = lexer;
            Stack = new();
        }

        #endregion

        #region properties

        /// <summary>Lexical analyzer</summary>
        public Lexer Lexer { get; }

        /// <summary>Scope source stack</summary>
        public QuickStack<ScopeDef1Src> Stack { get; }

        #endregion
    }
}