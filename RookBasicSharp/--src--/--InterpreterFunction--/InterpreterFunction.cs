using System;

namespace RookBasicSharp;

/// <summary>Represents a BASIC function</summary>
/// <param name="name">Function name</param>
/// <param name="action">Function action</param>
public readonly struct InterpreterFunction(string name, InterpreterFunctionAction action)
{
    #region const

    private static Value DummyAction(IInterpreterFunctionContext context) => default;

    #endregion

    #region fields

    private readonly string? f_Name = name;

    private readonly InterpreterFunctionAction? f_Action = action;

    #endregion

    #region properties

    /// <summary>Function name</summary>
    public string Name => f_Name ?? "";

    /// <summary>Function action</summary>
    public InterpreterFunctionAction Action => f_Action ?? DummyAction;

    #endregion

    #region methods

    /// <summary>Deconstructor for <see cref="InterpreterFunction"/></summary>
    /// <param name="name">Function name</param>
    /// <param name="action">Function action</param>
    public void Deconstruct(out string name, out InterpreterFunctionAction action)
    {
        name = Name;
        action = Action;
    }

    #endregion
}