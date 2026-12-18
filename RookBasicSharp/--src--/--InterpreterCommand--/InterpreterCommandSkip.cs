using System;
using System.Collections.Generic;

namespace RookBasicSharp;

/// <summary>Represents a command skip action</summary>
/// <param name="context">Skip context</param>
/// <exception cref="BasicException">
///     An error occurred
/// </exception>
public delegate void InterpreterCommandSkip(IInterpreterCommandSkipContext context);