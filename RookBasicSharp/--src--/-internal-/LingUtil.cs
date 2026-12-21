using System;
using System.Collections.Generic;
using System.Text;

namespace RookBasicSharp;

internal static class LingUtil
{
    /// <summary>Connects nouns with a coordinating conjunction</summary>
    /// <typeparam name="T">Object type</typeparam>
    /// <param name="nouns">Nouns</param>
    /// <param name="conjuction">Coordinating conjunction</param>
    /// <returns>Resulting string</returns>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="nouns"/> is null
    /// </exception>
    public static string Connect<T>(IReadOnlyCollection<T> nouns, string? conjuction)
    {
        try
        {
            if (nouns.Count > 0)
            {
                StringBuilder sb = new();
                if (conjuction is not null && nouns.Count <= 2)
                {
                    var @enum = nouns.GetEnumerator();
                    @enum.Reset();
                    // Noun 0
                    @enum.MoveNext();
                    sb.Append($"{@enum.Current}");
                    // Noun 1
                    if (nouns.Count == 2)
                    {
                        @enum.MoveNext();
                        sb.Append($" {conjuction} {@enum.Current}");
                    }
                }
                else
                {
                    int count = 0;
                    foreach (var noun in nouns)
                    {
                        if (count++ > 0)
                            sb.Append(", ");
                        if (count == nouns.Count && conjuction is not null)
                            sb.Append($"{conjuction} ");
                        sb.Append($"{noun}");
                    }
                }
                return sb.ToString();
            }
            return "";
        }
        catch when (nouns is null)
        {
            throw new ArgumentNullException(nameof(nouns));
        }
    }

    /// <summary>Creates an uppercase string representation of the object</summary>
    /// <param name="input">Input object</param>
    /// <returns>Created string</returns>
    public static string UpCase(this object? input) => $"{input}".ToUpper();
    
    /// <summary>Creates a lowercase string representation of the object</summary>
    /// <param name="input">Input object</param>
    /// <returns>Created string</returns>
    public static string LoCase(this object? input) => $"{input}".ToLower();
}