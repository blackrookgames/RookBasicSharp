using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;

namespace RookBasicSharp;

/// <summary>Represents a BASIC interpreter</summary>
public class Interpreter
{
    #region init

    /// <summary>Initializer for <see cref="Interpreter"/></summary>
    /// <param name="inStream">Stream for user input</param>
    /// <param name="outStream">Stream for text output</param>
    public Interpreter(TextReader? inStream = null, TextWriter? outStream = null)
    {
        f_InStream = (inStream is null) ? Console.In : inStream;
        f_OutStream = (outStream is null) ? Console.Out : outStream;
        f_Variables = new(this);
        f_Commands = new(this)
        {
            { "ASSERT", BuiltInCommands.Assert, BuiltInCommands.SkipAssert },
            { "PRINT", BuiltInCommands.Print,  BuiltInCommands.SkipPrint },
            { "INPUT", BuiltInCommands.Input, BuiltInCommands.SkipInput },
        };
        f_Functions = new(this)
        {
            { "STR", BuiltInFunctions.Str },
            { "NUM", BuiltInFunctions.Num },
            { "ISSTR", BuiltInFunctions.IsStr },
            { "ISNUM", BuiltInFunctions.IsNum },
            { "ISARR", BuiltInFunctions.IsArr },
            { "ABS", BuiltInFunctions.Abs },
            { "MIN", BuiltInFunctions.Min },
            { "MAX", BuiltInFunctions.Max },
            { "NOT", BuiltInFunctions.Not },
        };
    }

    #endregion

    #region fields

    private readonly TextReader f_InStream;
    private readonly TextWriter f_OutStream;

    private readonly InterpreterVariableCollection f_Variables;
    private readonly InterpreterCommandCollection f_Commands;
    private readonly InterpreterFunctionCollection f_Functions;

    #endregion

    #region properties

    /// <summary>Stream for user input</summary>
    public TextReader InStream => f_InStream;

    /// <summary>Stream for text output</summary>
    public TextWriter OutStream => f_OutStream;

    /// <summary>Defined variables</summary>
    public InterpreterVariableCollection Variables => f_Variables;

    /// <summary>Commands</summary>
    public InterpreterCommandCollection Commands => f_Commands;

    /// <summary>Functions</summary>
    public InterpreterFunctionCollection Functions => f_Functions;

    #endregion

    #region methods

    /// <summary>Executes the specified BASIC code</summary>
    /// <param name="code">Code to execute</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="code"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    public void Execute(string code)
    {
        try
        { InterpreterContext.Execute(this, code); }
        catch when (code is null)
        { throw new ArgumentNullException(nameof(code)); }
    }

    #endregion
}