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
        #region fields

        private static CallableCollection? f_BICallables = null;
        private static ConstantCollection? f_BIConstants = null;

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

        private static Exception MM_BadProperty(PropertyInfo? property, string? message)
        {
            StringBuilder sb = new();
            // Message
            if (message is not null)
            {
                sb.Append(message);
                if (property is not null)
                    sb.Append(' ');
            }
            // Property
            if (property is not null)
                sb.Append($"{property.DeclaringType?.Name}.{property.Name}");
            // Create exception
            return new(sb.ToString());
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
            if (f_BICallables is null || f_BIConstants is null)
            {
                // Get types
                Type[] types;
                try
                { types = Assembly.GetExecutingAssembly().GetTypes(); }
                catch
                { types = [typeof(BuiltIns)]; }
                // Loop thru types
                CallableCollection callables = [];
                Dictionary<CallableHeader, CallableSpecial> specialActions = [];
                Dictionary<CallableHeader, CallableSkip> specialSkips = [];
                ConstantCollection constants = [];
                foreach (var type in types)
                {
                    // Loop thru methods
                    foreach (var method in type.GetMethods(BINDS | BindingFlags.Static))
                    {
                        var attr = method.GetCustomAttribute<BuiltInAttribute>();
                        if (attr is not null)
                        {
                            // Make sure method is static
                            if (!method.IsStatic)
                                throw MM_BadMethod(method, "Method must be static.");
                            // Is this a regular command/function?
                            if (MM_TryDelegate<CallableAction>(method, out var cmdAction))
                            {
                                var header = CallableHeader.CreateRegular(
                                    attr.Name, attr.InputCount, attr.OutputCount);
                                if (!callables.TryAdd(new(header, cmdAction)))
                                    throw MM_BadMethod(method, $"{header} already defined.");
                            }
                            // No! Is this a special action?
                            else if (MM_TryDelegate<CallableSpecial>(method, out var cmdSpec))
                            {
                                var header = CallableHeader.CreateSpecial(attr.Name);
                                if (!specialActions.TryAdd(header, cmdSpec))
                                {
                                    throw MM_BadMethod(method, string.Format(
                                        "Special action already defined for {0}.",
                                        attr.Name));
                                }
                            }
                            // No! Is this a special-skip action?
                            else if (MM_TryDelegate<CallableSkip>(method, out var cmdSkip))
                            {
                                var header = CallableHeader.CreateSpecial(attr.Name);
                                if (!specialSkips.TryAdd(header, cmdSkip))
                                {
                                    throw MM_BadMethod(method, string.Format(
                                        "Special-skip action already defined for {0}.",
                                        attr.Name));
                                }
                            }
                            // No!
                            else
                            {
                                throw MM_BadMethod(method, "Unsupported method.");
                            }
                        }
                    }
                    // Loop thru properties
                    foreach (var property in type.GetProperties(BINDS | BindingFlags.Static))
                    {
                        var attr = property.GetCustomAttribute<BuiltInAttribute>();
                        if (attr is not null)
                        {
                            // Make sure there's a get accessor
                            if (property.GetMethod is null) throw MM_BadProperty(
                                property, "Property must contain a get accessor.");
                            // Make sure there's no set accessor
                            if (property.SetMethod is not null) throw MM_BadProperty(
                                property, "Property cannot contain a set accessor.");
                            // Make sure property is static
                            if (!property.GetMethod.IsStatic) throw MM_BadProperty(
                                property, "Property must be static.");
                            // Make sure property returns Value
                            if (property.PropertyType != typeof(Value)) throw MM_BadProperty(
                                property, $"Property type must be {typeof(Value)}.");
                            // Add property
                            var value = (Value)property.GetValue(null)!;
                            if (!constants.TryAdd(new(attr.Name, value))) throw MM_BadProperty(
                                property, $"{attr.Name.UpCase()} constant already exists.");

                        }
                    }
                }
                // Add built-in commands/functions
                f_BICallables = [];
                f_BICallables.EnsureCapacity(callables.Count + specialActions.Count);
                foreach (var callable in callables)
                {
                    f_BICallables.Add(callable);
                }
                foreach ((var header, var action) in specialActions)
                {
                    if (!specialSkips.TryGetValue(header, out var skip))
                        throw new Exception($"Missing special-skip action for {header.Name}.");
                    f_BICallables.Add(new(header, action, skip));
                }
                // Add built-in constants
                f_BIConstants = constants;
            }
        }

        #endregion

        #region methods

        /// <summary>Adds the built-in commands/functions to the specified collection</summary>
        /// <param name="collection">Collection</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="collection"/> is null
        /// </exception>
        public static void AddBuiltIns(CallableCollection collection)
        {
            ArgumentNullException.ThrowIfNull(collection);
            MM_EnsureBuiltInsExist();
            foreach (var callable in f_BICallables!)
                collection.TryAdd(callable);
        }

        /// <summary>Adds the built-in constants to the specified collection</summary>
        /// <param name="collection">Collection</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="collection"/> is null
        /// </exception>
        public static void AddBuiltIns(ConstantCollection collection)
        {
            ArgumentNullException.ThrowIfNull(collection);
            MM_EnsureBuiltInsExist();
            foreach (var constant in f_BIConstants!)
                collection.TryAdd(constant);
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
        f_Variables = [];
        f_Callables = [];
        f_Constants = [];
        BICmdFuncs.AddBuiltIns(f_Callables);
        BICmdFuncs.AddBuiltIns(f_Constants);
    }

    #endregion

    #region fields

    private readonly TextReader f_InStream;
    private readonly TextWriter f_OutStream;

    private readonly VariableCollection f_Variables;
    private readonly CallableCollection f_Callables;
    private readonly ConstantCollection f_Constants;

    #endregion

    #region properties

    /// <summary>Stream for user input</summary>
    public TextReader InStream => f_InStream;

    /// <summary>Stream for text output</summary>
    public TextWriter OutStream => f_OutStream;

    /// <summary>Global variables</summary>
    public VariableCollection Variables => f_Variables;

    /// <summary>Global commands/functions</summary>
    public CallableCollection Callables => f_Callables;

    /// <summary>Global constants</summary>
    public ConstantCollection Constants => f_Constants;

    #endregion

    #region methods

    /// <summary>Dumps information about the specified BASIC code</summary>
    /// <param name="code">Code to execute</param>
    /// <param name="output">Output stream</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="code"/> is null
    /// </exception>
    /// <exception cref="BasicException">
    ///     BASIC code is invalid
    /// </exception>
    public void Dump(string code, TextWriter? output = null)
    {
        try
        { InterpreterContext.Dump(this, code, output); }
        catch when (code is null)
        { throw new ArgumentNullException(nameof(code)); }
    }

    /// <summary>Executes the specified BASIC code</summary>
    /// <param name="code">Code to execute</param>
    /// <param name="stackSize">Stack size</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="code"/> is null
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    ///     <paramref name="stackSize"/> is negative or zero
    /// </exception>
    /// <exception cref="BasicException">
    ///     An error occurred
    /// </exception>
    public void Execute(string code, int stackSize = 512)
    {
        try
        {
            InterpreterContext.Execute(this, code, stackSize);
        }
        catch when (code is null)
        {
            throw new ArgumentNullException(nameof(code));
        }
        catch when (stackSize <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(stackSize), 
                "Stack size must be greater than zero.");
        }
    }

    #endregion
}