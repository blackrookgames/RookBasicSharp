using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace RookBasicSharp;

internal partial class InterpreterContext
{
    private record StatementInfo(
        StatementInfo.ParseAction Parse, 
        StatementInfo.ExecAction Exec)
    {
        public delegate void ParseAction(ParseContext context);
        public delegate void ExecAction(InterpreterContext context);
    }
}