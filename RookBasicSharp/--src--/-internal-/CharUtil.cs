namespace RookBasicSharp;

internal static class CharUtil
{
    /// <summary>Checks whether or not the character is a letter</summary>
    /// <param name="c">Character</param>
    /// <returns>Whether or not the character is a letter</returns>
    public static bool IsLetter(this char c) =>
        char.IsLetter(c);
    
    /// <summary>Checks whether or not the character is a digit</summary>
    /// <param name="c">Character</param>
    /// <returns>Whether or not the character is a digit</returns>
    public static bool IsDigit(this char c) =>
        char.IsDigit(c);

    /// <summary>Checks whether or not the character is a letter or digit</summary>
    /// <param name="c">Character</param>
    /// <returns>Whether or not the character is a letter or digit</returns>
    public static bool IsLetterOrDigit(this char c) =>
        char.IsLetterOrDigit(c);

    /// <summary>Checks whether or not the character is a letter or underscore</summary>
    /// <param name="c">Character</param>
    /// <returns>Whether or not the character is a letter or underscore</returns>
    public static bool IsLetterOrUnderscore(this char c) =>
        char.IsLetter(c) || c == '_';
        
    /// <summary>Checks whether or not the character is a letter, digit, or underscore</summary>
    /// <param name="c">Character</param>
    /// <returns>Whether or not the character is a letter, digit, or underscore</returns>
    public static bool IsLetterDigitOrUnderscore(this char c) =>
        char.IsLetterOrDigit(c) || c == '_';
}