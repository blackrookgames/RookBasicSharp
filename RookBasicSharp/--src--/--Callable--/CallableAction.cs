using System;
using System.Collections.Generic;
using System.IO;

namespace RookBasicSharp;

/// <summary>Represents a callable action</summary>
/// <param name="context">Context</param>
/// <exception cref="BasicException">
///     An error occurred
/// </exception>
public delegate void CallableAction(ICallableActionContext context);