using System;

namespace RookBasicSharp
{
    /// <summary>Thrown when a BASIC-related error occurs</summary>
    public class BasicException : Exception
    {
        #region init

        /// <summary>Initializer for <see cref="BasicException"/></summary>
        /// <param name="message">Error message</param>
        /// <param name="line">Line number</param>
        /// <param name="column">Column number</param>
        public BasicException(string? message, int line = 0, int column = 0) :
            base(MM_GenerateMessage(message, line, column))
        {
            f_BaseMessage = message;
            f_Line = line;
            f_Column = column;
        }

        /// <summary>Initializer for <see cref="BasicException"/></summary>
        /// <param name="message">Error message</param>
        /// <param name="inner">Inner exception</param>
        /// <param name="line">Line number</param>
        /// <param name="column">Column number</param>
        public BasicException(string? message, Exception? inner, int line = 0, int column = 0) : 
            base(MM_GenerateMessage(message, line, column), inner)
        {
            f_BaseMessage = message;
            f_Line = line;
            f_Column = column;
        }

        /// <summary>Initializer for <see cref="BasicException"/></summary>
        /// <param name="message">Error message</param>
        /// <param name="marker">Line/column marker</param>
        public BasicException(string? message, Marker marker) :
            this(message, line: marker.Line, column: marker.Column)
        { }

        /// <summary>Initializer for <see cref="BasicException"/></summary>
        /// <param name="message">Error message</param>
        /// <param name="inner">Inner exception</param>
        /// <param name="marker">Line/column marker</param>
        public BasicException(string? message, Exception? inner, Marker marker) : 
            this(message, inner, line: marker.Line, column: marker.Column)
        { }

        #endregion

        #region fields

        private readonly string? f_BaseMessage;
        private readonly int f_Line;
        private readonly int f_Column; 

        #endregion

        #region properties

        /// <summary>Base message</summary>
        public string? BaseMessage => f_BaseMessage;

        /// <summary>Line number</summary>
        public int Line => f_Line;

        /// <summary>Column number</summary>
        public int Column => f_Column;

        #endregion

        #region private methods

        private static string? MM_GenerateMessage(string? message, int line, int column)
        {
            if (line > 0)
            {
                string desc = $"Line {line}" + ((column > 0) ? $" Column {column}" : "") + ".";
                return (message is null) ? desc : $"{message} {desc}";
            }
            return message;
        }

        #endregion
    }
}
