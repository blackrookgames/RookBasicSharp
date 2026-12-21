using System;

namespace RookBasicSharp;

/// <summary>Represents an action for skipping a special command</summary>
/// <param name="context">Context</param>
/// <exception cref="ArgumentNullException">
///     <paramref name="context"/> is null
/// </exception>
/// <exception cref="BasicException">
///     An error occurred
/// </exception>
public delegate void CallableSkip(ICallableSkipContext context);