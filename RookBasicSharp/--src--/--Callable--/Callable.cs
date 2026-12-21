using System;

namespace RookBasicSharp;

/// <summary>Represents a callable command or function</summary>
public readonly struct Callable
{
    #region init

    /// <summary>Initializer for <see cref="Callable"/></summary>
    /// <param name="header">Header</param>
    /// <param name="action">Callable action</param>
    /// <exception cref="ArgumentException">
    ///     <paramref name="header"/> indicates a special command
    /// </exception>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="action"/> is null
    /// </exception>
    public Callable(CallableHeader header, CallableAction action)
    {
        if (header.Special) throw new ArgumentException(
            "Header indicates a special command.", nameof(header));
        ArgumentNullException.ThrowIfNull(action);
        f_Header = header;
        f_Action = action;
    }

    /// <summary>Initializer for <see cref="Callable"/></summary>
    /// <param name="header">Header</param>
    /// <param name="action">Action for executing the special command</param>
    /// <param name="skip">Action for skipping the special command</param>
    /// <exception cref="ArgumentException">
    ///     <paramref name="header"/> does not indicate a special command
    /// </exception>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="action"/> is null
    ///     <br/>or<br/>
    ///     <paramref name="skip"/> is null
    /// </exception>
    public Callable(CallableHeader header, CallableSpecial action, CallableSkip skip)
    {
        if (!header.Special) throw new ArgumentException(
            "Header does not indicate a special command.", nameof(header));
        ArgumentNullException.ThrowIfNull(action);
        ArgumentNullException.ThrowIfNull(skip);
        f_Header = header;
        f_Action = action;
        f_Skip = skip;
    }

    #endregion

    #region fields

    private readonly CallableHeader f_Header;
    private readonly object? f_Action;
    private readonly object? f_Skip;

    #endregion

    #region properties

    /// <summary>Header</summary>
    public CallableHeader Header => f_Header;

    #endregion

    #region methods

    /// <summary>Executes the standard command or function</summary>
    /// <param name="context">Context</param>
    /// <exception cref="InvalidOperationException">
    ///     This is a special command
    /// </exception>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    public void Run(ICallableActionContext context)
    {
        if (f_Header.Special) throw new InvalidOperationException(
           "Cannot run a special command as a standard command or function.");
        ArgumentNullException.ThrowIfNull(context);
        if (f_Action is not null)
            ((CallableAction)f_Action)(context);
    }

    /// <summary>Executes the special command</summary>
    /// <param name="context">Context</param>
    /// <exception cref="InvalidOperationException">
    ///     This is not a special command
    /// </exception>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    public void Run(ICallableSpecialContext context)
    {
        if (!f_Header.Special) throw new InvalidOperationException(
            "Cannot run a regular command/function as a special command.");
        ArgumentNullException.ThrowIfNull(context);
        if (f_Action is not null)
            ((CallableSpecial)f_Action)(context);
    }

    /// <summary>Skips the special command</summary>
    /// <param name="context">Context</param>
    /// <exception cref="InvalidOperationException">
    ///     This is not a special command
    /// </exception>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="context"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    public void Skip(ICallableSkipContext context)
    {
        if (!f_Header.Special) throw new InvalidOperationException(
            "Cannot skip a regular command/function.");
        ArgumentNullException.ThrowIfNull(context);
        if (f_Skip is not null)
            ((CallableSkip)f_Skip)(context);
    }

    #endregion
}