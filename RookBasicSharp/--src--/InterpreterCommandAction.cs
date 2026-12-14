using System;
using System.Collections.Generic;

namespace RookBasicSharp;

/// <summary>Represents a command action</summary>
/// <param name="context">Interpreter context</param>
/// <exception cref="BasicException">
///     An error occurred
/// </exception>
public delegate void InterpreterCommandAction(IInterpreterContext context);