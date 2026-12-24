using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;

namespace RookBasicSharp;

internal partial class InterpreterContext
{
    /// <remarks>
    ///     Assume
    ///     <br/>- <paramref name="src"/> is not null
    /// </remarks>
    private class LabelCollectionWrapper(IReadOnlyDictionary<string, LineColumnCoord> src) :
        IROLabelCollection
    {
        #region fields

        private readonly IReadOnlyDictionary<string, LineColumnCoord> f_Src = src;

        #endregion

        #region private methods

        private IEnumerator<Label> MM_GetEnumerator()
        {
            foreach ((var name, var dest) in f_Src)
                yield return new(name, dest);
        }

        #endregion

        #region IROLabelCollection

        public int Count => f_Src.Count;

        public Label this[string? name]
        {
            get
            {
                if (TryGet(name, out var label)) return label;
                throw new BasicException($"No label named {name}.");
            }
        }

        public bool Exists(string? name)
        {
            return TryGet(name, out _);
        }

        public bool TryGet(string? name, [MaybeNullWhen(false)] out Label label)
        {
            if (name is not null)
            {
                if (f_Src.TryGetValue(name, out var dest))
                {
                    label = new(name, dest);
                    return true;
                }
            }
            label = default;
            return false;
        }

        public IEnumerator<Label> GetEnumerator() => MM_GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => MM_GetEnumerator();

        #endregion
    }
}