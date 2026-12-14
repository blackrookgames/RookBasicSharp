using System;

namespace RookBasicSharp;

/// <summary>Represents a BASIC command</summary>
/// <param name="name">Command name</param>
/// <param name="action">Command action</param>
public readonly struct InterpreterCommand(string name, InterpreterCommandAction action)
{
    #region const

    private static void DummyAction(IInterpreterCommandContext context) { }

    #endregion

    #region fields

    private readonly string? f_Name = name;

    private readonly InterpreterCommandAction? f_Action = action;

    #endregion

    #region properties

    /// <summary>Command name</summary>
    public string Name => f_Name ?? "";

    /// <summary>Command action</summary>
    public InterpreterCommandAction Action => f_Action ?? DummyAction;

    #endregion

    #region methods

    /// <summary>Deconstructor for <see cref="InterpreterCommand"/></summary>
    /// <param name="name">Command name</param>
    /// <param name="action">Command action</param>
    public void Deconstruct(out string name, out InterpreterCommandAction action)
    {
        name = Name;
        action = Action;
    }

    #endregion
}