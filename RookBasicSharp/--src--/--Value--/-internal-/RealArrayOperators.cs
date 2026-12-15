using System;
using System.Collections;
using System.Text;

namespace RookBasicSharp;

/// <summary>Represents number array operators</summary>
internal class RealArrayOperators : ArrayOperators<decimal>
{
    #region ArrayOperators

    protected override string PP_ToString(decimal contentItem)
    {
        return contentItem.ToString();
    }

    #endregion
}