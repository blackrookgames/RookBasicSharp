using System;

namespace RookBasicSharp;

/// <summary>Represents a BASIC command</summary>
/// <param name="name">Command name</param>
/// <param name="action">Command action</param>
/// <param name="skip">Command skip action</param>
public readonly struct InterpreterCommand(string name, 
    InterpreterCommandAction action, InterpreterCommandSkip skip)
{
    #region const

    private static void DummyAction(IInterpreterCommandContext context) { }
    private static void DummySkip(IInterpreterCommandSkipContext context) { }

    #endregion

    #region fields

    private readonly string? f_Name = name;
    private readonly InterpreterCommandAction? f_Action = action;
    private readonly InterpreterCommandSkip? f_Skip = skip;

    #endregion

    #region properties

    /// <summary>Command name</summary>
    public string Name => f_Name ?? "";

    /// <summary>Command action</summary>
    public InterpreterCommandAction Action => f_Action ?? DummyAction;

    /// <summary>Command skip action</summary>
    public InterpreterCommandSkip Skip => f_Skip ?? DummySkip;

    #endregion

    #region methods

    /// <summary>Deconstructor for <see cref="InterpreterCommand"/></summary>
    /// <param name="name">Command name</param>
    /// <param name="action">Command action</param>
    /// <param name="skip">Command skip action</param>
    public void Deconstruct(out string name, 
        out InterpreterCommandAction action, out InterpreterCommandSkip skip)
    {
        name = Name;
        action = Action;
        skip = Skip;
    }

    #endregion
}