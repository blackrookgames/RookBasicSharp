using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Reflection;
using System.Text;

namespace RookBasicSharp;

/// <summary>Represents a BASIC interpreter</summary>
public class Interpreter
{
    #region nested

    private static class BICmdFuncs
    {
        #region nested

        public class BuiltInItem
        {
            public InterpreterCommandAction? Command { get; set; }
            public InterpreterCommandSkip? CommandSkip { get; set; }
            public InterpreterFunctionAction? Function { get; set; }
        }

        #endregion

        #region fields

        private static Dictionary<string, InterpreterCommand>? f_BuildInCommands = null;
        private static Dictionary<string, InterpreterFunction>? f_BuildInFunctions = null;

        #endregion

        #region private methods

        private static bool MM_TryDelegate<TDelegate>(MethodInfo method, 
            [MaybeNullWhen(false)] out TDelegate @delegate)
            where TDelegate: Delegate
        {
            try
            {
                var del = Delegate.CreateDelegate(typeof(TDelegate), method);
                if (del is not null)
                {
                    @delegate = (TDelegate)del;
                    return true;
                }
                @delegate = default;
                return false;
            }
            catch when (method is null)
            { 
                throw new ArgumentNullException(nameof(method));
            }
            catch
            {
                @delegate = default;
                return false;
            }
        }

        private static Exception MM_BadMethod(MethodInfo? method, string? message)
        {
            StringBuilder sb = new();
            // Message
            if (message is not null)
            {
                sb.Append(message);
                if (method is not null)
                    sb.Append(' ');
            }
            // Method
            if (method is not null)
            {
                sb.Append($"{method.DeclaringType?.Name}.{method.Name}");
                // Generic arguments
                Type[] genArgs;
                try { genArgs = method.GetGenericArguments(); }
                catch { genArgs = []; }
                if (genArgs.Length > 0)
                    sb.Append($"<{new string(',', genArgs.Length - 1)}>");
                // Parameters
                var @params = method.GetParameters();
                sb.Append('(');
                for (int i = 0; i < @params.Length; ++i)
                {
                    if (i > 0) sb.Append(',');
                    sb.Append(@params[i].ParameterType.Name);
                }
                sb.Append(')');
            }
            // Create exception
            return new(sb.ToString());
        }

        private static void MM_EnsureBuiltInsExist()
        {
            const BindingFlags BINDS = 
                BindingFlags.Instance | 
                BindingFlags.Public | 
                BindingFlags.NonPublic;
            if (f_BuildInCommands is null || f_BuildInFunctions is null)
            {
                // Get types
                Type[] types;
                try
                { types = Assembly.GetExecutingAssembly().GetTypes(); }
                catch
                { types = [typeof(BuiltIns)]; }
                // Loop thru types
                Dictionary<string, BuiltInItem> builtIns = [];
                foreach (var type in types)
                {
                    // Loop thru methods
                    foreach (var method in type.GetMethods(BINDS | BindingFlags.Static))
                    {
                        var attr = method.GetCustomAttribute<BuiltInAttribute>();
                        if (attr is not null)
                        {
                            // Get or create dictionary entry
                            if (!builtIns.TryGetValue(attr.Name, out var item))
                            {
                                item = new();
                                builtIns.Add(attr.Name, item);
                            }
                            // Is this a command action?
                            if (MM_TryDelegate<InterpreterCommandAction>(method, out var cmdAction))
                            {
                                if (item.Command is not null)
                                {
                                    throw MM_BadMethod(method, string.Format(
                                        "Command action already defined for {0}.",
                                        attr.Name));
                                }
                                item.Command = cmdAction;
                            }
                            // No! Is this a command-skip action?
                            else if (MM_TryDelegate<InterpreterCommandSkip>(method, out var cmdSkip))
                            {
                                if (item.CommandSkip is not null)
                                {
                                    throw MM_BadMethod(method, string.Format(
                                        "Command-skip action already defined for {0}.",
                                        attr.Name));
                                }
                                item.CommandSkip = cmdSkip;
                            }
                            // No! Is this a function action?
                            else if (MM_TryDelegate<InterpreterFunctionAction>(method, out var funcAction))
                            {
                                if (item.Function is not null)
                                {
                                    throw MM_BadMethod(method, string.Format(
                                        "Function action already defined for {0}.",
                                        attr.Name));
                                }
                                item.Function = funcAction;
                            }
                            // No!
                            else
                            {
                                throw MM_BadMethod(method, "Unsupported method.");
                            }
                        }
                    }
                }
                // Add build-in commands/functions
                f_BuildInCommands = new(StringComparer.OrdinalIgnoreCase);
                f_BuildInFunctions = new(StringComparer.OrdinalIgnoreCase);
                foreach ((var name, var item) in builtIns)
                {
                    // Command
                    if (item.Command is not null || item.CommandSkip is not null)
                    {
                        if (item.Command is null)
                            throw new Exception($"Missing command action for {name}.");
                        if (item.CommandSkip is null)
                            throw new Exception($"Missing command-skip action for {name}.");
                        f_BuildInCommands.Add(name, new(name, item.Command, item.CommandSkip));
                    }
                    // Function
                    if (item.Function is not null)
                        f_BuildInFunctions.Add(name, new(name, item.Function));
                }
            }
        }

        #endregion

        #region methods

        /// <summary>Adds the built-in BASIC commands to the specified collection</summary>
        /// <param name="collection">Command collection</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="collection"/> is null
        /// </exception>
        public static void AddBuiltInCommands(InterpreterCommandCollection collection)
        {
            ArgumentNullException.ThrowIfNull(collection);
            MM_EnsureBuiltInsExist();
            foreach (var command in f_BuildInCommands!.Values)
                collection.TryAdd(command.Name, command.Action, command.Skip);
        }

        /// <summary>Adds the built-in BASIC functions to the specified collection</summary>
        /// <param name="collection">Function collection</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="collection"/> is null
        /// </exception>
        public static void AddBuiltInFunctions(InterpreterFunctionCollection collection)
        {
            ArgumentNullException.ThrowIfNull(collection);
            MM_EnsureBuiltInsExist();
            foreach (var function in f_BuildInFunctions!.Values)
                collection.TryAdd(function.Name, function.Action);
        }

        #endregion
    }

    #endregion

    #region init

    /// <summary>Initializer for <see cref="Interpreter"/></summary>
    /// <param name="inStream">Stream for user input</param>
    /// <param name="outStream">Stream for text output</param>
    public Interpreter(TextReader? inStream = null, TextWriter? outStream = null)
    {
        f_InStream = (inStream is null) ? Console.In : inStream;
        f_OutStream = (outStream is null) ? Console.Out : outStream;
        f_Variables = new(this);
        f_Commands = new(this);
        f_Functions = new(this);
        BICmdFuncs.AddBuiltInCommands(f_Commands);
        BICmdFuncs.AddBuiltInFunctions(f_Functions);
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