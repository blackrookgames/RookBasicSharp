using System;

namespace RookBasicSharp;

/// <summary>Indicates a built-in BASIC command or function</summary>
[AttributeUsage(AttributeTargets.Method)]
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
    }

    #endregion

    #region properties

    /// <summary>Command/function name</summary>
    public string Name { get; }

    #endregion
}