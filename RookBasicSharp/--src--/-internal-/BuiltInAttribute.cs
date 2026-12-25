using System;

namespace RookBasicSharp;

/// <summary>Indicates a built-in BASIC command or function</summary>
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property)]
internal class BuiltInAttribute : Attribute
{
    #region init

    /// <summary>Initializer for <see cref="BuiltInAttribute"/></summary>
    /// <param name="name">Command/function name</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="name"/> is null
    /// </exception>
    public BuiltInAttribute(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        Name = name;
        InputCount = -1;
        OutputCount = -1;
    }

    /// <summary>Initializer for <see cref="BuiltInAttribute"/></summary>
    /// <param name="name">Command/function name</param>
    /// <param name="inputCount">Number of input arguments</param>
    /// <param name="outputCount">Number of output arguments</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="name"/> is null
    /// </exception>
    public BuiltInAttribute(string name, int inputCount, int outputCount)
    {
        ArgumentNullException.ThrowIfNull(name);
        Name = name;
        InputCount = inputCount;
        OutputCount = outputCount;
    }

    #endregion

    #region properties

    /// <summary>Command/function name</summary>
    public string Name { get; }

    /// <summary>Number of input arguments</summary>
    public int InputCount { get; }

    /// <summary>Number of output arguments</summary>
    public int OutputCount { get; }

    #endregion
}