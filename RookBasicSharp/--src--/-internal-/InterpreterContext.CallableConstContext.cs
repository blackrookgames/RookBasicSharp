using System;
using System.Collections.Generic;
using System.IO;

namespace RookBasicSharp;

internal partial class InterpreterContext
{
    /// <remarks>
    ///     Assume
    ///     <br/>- <paramref name="input"/> is not null
    /// </remarks>
    private class CallableConstContext(IReadOnlyList<Value> input) : ICallableActionContext
    {
        #region nested

        private class ConstScope : ICallableScope
        {
            public static ConstScope Instance { get; } = new();

            private static readonly IROVariableCollection EmptyVariables = 
                new VariableCollection().AsReadOnly();
            private static readonly IROCallableCollection EmptyCallables = 
                new CallableCollection().AsReadOnly();
            private static readonly LabelCollectionWrapper EmptyLabels = 
                new(new Dictionary<string, LineColumnCoord>());
            private static readonly DataReader EmptyData = 
                new([]);
            private static readonly Value[] EmptyInput = [];
            private static readonly ValueRef[] EmptyOutput = [];

            public IROVariableCollection Variables => EmptyVariables;
            public IROCallableCollection Callables => EmptyCallables;
            public IROLabelCollection Labels => EmptyLabels;
            public DataReader DataReader => EmptyData;
            public IReadOnlyList<Value> Input => EmptyInput;
            public IReadOnlyList<ValueRef> Output => EmptyOutput;
        }

        private class ConstInterpreter : ICallableInterpreter
        {
            public static ConstInterpreter Instance { get; } = new();

            public TextReader InStream => Console.In;
            public TextWriter OutStream => Console.Out;
        }

        #endregion

        #region ICallableActionContext

        public IReadOnlyList<Value> Input { get; } = input;
        public IReadOnlyList<ValueRef> Output { get; } = [new ValueRef()];

        ICallableScope ICallableActionContext.Scope => ConstScope.Instance;
        ICallableInterpreter ICallableActionContext.Interpreter => ConstInterpreter.Instance;

        #endregion

    }
}