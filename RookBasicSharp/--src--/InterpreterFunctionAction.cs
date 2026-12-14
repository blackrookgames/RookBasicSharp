using System;
using System.Collections.Generic;

namespace RookBasicSharp;

/// <summary>Represents a function action</summary>
/// <param name="context">Context</param>
/// <returns>Return value</returns>
/// <exception cref="BasicException">
///     An error occurred
/// </exception>
public delegate Value InterpreterFunctionAction(IInterpreterFunctionContext context);