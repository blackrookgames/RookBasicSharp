using System;
using System.Collections.Generic;

namespace RookBasicSharp;

internal partial class InterpreterContext
{
    /// <summary>Represents pre-interpretation scope data</summary>
    private class PreScope
    {
        #region properties
        
        public LineColumnCoord Def { get; set; }
        public LineColumnCoord Entry { get; set; }
        public LineColumnCoord Exit { get; set; }
        public PreLocalVars LocalVars { get; } = [];
        public Dictionary<LineColumnCoord, LineColumnCoord> Ifs { get; } = [];
        public Dictionary<LineColumnCoord, LineColumnCoord> Fors { get; } = [];
        public Dictionary<CallableHeader, PreScope> Nested { get; } = [];

        public Dictionary<string, LineColumnCoord> Labels { get; } = [];
        public Dictionary<LineColumnCoord, CallableHeader> Calls { get; } = [];

        public QuickStack<Token> ExtractionStack { get; } = new();

        #endregion

        #region methods

        /// <summary>TODO: Remove</summary>
        public void Test(int indentAmount = 0)
        {
            static string createIndent(int indentAmount) =>
                new(' ', Math.Max(0, indentAmount) * 2);
            string indent = createIndent(indentAmount);
            string indent2 = createIndent(indentAmount + 1);
            // Points
            Console.WriteLine($"{indent}Def: {Def}");
            Console.WriteLine($"{indent}Entry: {Entry}");
            Console.WriteLine($"{indent}Exit: {Exit}");
            // Local variables
            var inputVars = LocalVars.GetInput();
            var outputVars = LocalVars.GetOutput();
            HashSet<string> localVars = [..LocalVars];
            foreach (var @var in inputVars) localVars.Remove(@var);
            foreach (var @var in outputVars) localVars.Remove(@var);
            if (inputVars.Length > 0)
                Console.WriteLine($"{indent}Input: {LingUtil.Connect(inputVars, null)}");
            if (outputVars.Length > 0)
                Console.WriteLine($"{indent}Output: {LingUtil.Connect(outputVars, null)}");
            if (localVars.Count > 0)
                Console.WriteLine($"{indent}Local: {LingUtil.Connect(localVars, null)}");
            // Ifs
            if (Ifs.Count > 0)
            {
                Console.WriteLine($"{indent}Ifs:");
                foreach (var item in Ifs)
                    Console.WriteLine($"{indent2}{item}");
            }
            // Fors
            if (Fors.Count > 0)
            {
                Console.WriteLine($"{indent}Fors:");
                foreach (var item in Fors)
                    Console.WriteLine($"{indent2}{item}");
            }
            // Nested
            if (Nested.Count > 0)
            {
                Console.WriteLine($"{indent}Nested:");
                foreach ((var header, var scope) in Nested)
                {
                    Console.WriteLine($"{indent2}{header}:");
                    scope.Test(indentAmount: indentAmount + 2);
                }
            }
            // Labels
            if (Labels.Count > 0)
            {
                Console.WriteLine($"{indent}Labels:");
                foreach (var label in Labels)
                    Console.WriteLine($"{indent2}{label}:");
            }
            // Calls
            if (Calls.Count > 0)
            {
                Console.WriteLine($"{indent}Calls:");
                foreach (var call in Calls)
                    Console.WriteLine($"{indent2}{call}");
            }
        }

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
            throw MM_Err_Unexpected(token);
        }

        #endregion
    }
}