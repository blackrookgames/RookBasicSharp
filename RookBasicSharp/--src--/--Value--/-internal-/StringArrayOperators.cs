using System;
using System.Collections;
using System.Text;

namespace RookBasicSharp;

/// <summary>Represents string array operators</summary>
internal class StringArrayOperators : ArrayOperators<string>
{
    #region ArrayOperators

    protected override string PP_ToString(string contentItem)
    {
        return contentItem;
    }

    #endregion
}