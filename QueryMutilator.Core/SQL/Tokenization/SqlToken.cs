using System;
using System.Diagnostics;

namespace QueryMutilator.Core.SQL.Tokenization
{
    /// <summary>
    /// Represents a span of text identified by the <see cref="SqlTokenizer"/>.
    /// </summary>
    /// <remarks>
    /// A token does not store its own copy of the text. Instead, it retains
    /// a reference to the original SQL statement and exposes a range within
    /// that statement.
    ///
    /// This allows tokenization to operate efficiently while preserving the
    /// original source text.
    /// </remarks>
    [DebuggerDisplay("{Text} ({StartIndex}; {Length})")]
    public class SqlToken
    {
        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlToken"/> class.
        /// </summary>
        /// <param name="sourceText">
        /// The original SQL text from which the token was identified.
        /// </param>
        /// <param name="startIndex">
        /// The zero-based position where the token begins within the original text.
        /// </param>
        /// <param name="length">
        /// The number of characters contained in the token.
        /// </param>
        /// <param name="type">
        /// The lexical category assigned to the token.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="sourceText"/> is null.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Thrown when the specified span is outside the bounds of the original text.
        /// </exception>
        public SqlToken(string sourceText, int startIndex, int length, SqlTokenType type)
        {
            #region Sanity Checks

            ArgumentNullException.ThrowIfNull(sourceText, nameof(sourceText));

            if (type == SqlTokenType.None)
            {
                throw new ArgumentOutOfRangeException(nameof(type), "Type must have a value.");
            }

            if(startIndex < 0 || startIndex >= sourceText.Length)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(startIndex),
                    $"startIndex must be between 0 and {sourceText.Length - 1}.");
            }

            if (length < 0 || length > sourceText.Length)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(length),
                    $"length must be between 0 and {sourceText.Length - 1}.");
            }

            if (startIndex + length > sourceText.Length)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(length),
                    $"startIndex + length must be between 0 and {sourceText.Length - 1}.");
            }

            #endregion

            this.SourceText = sourceText;
            this.StartIndex = startIndex;
            this.Length = length;
            this.Type = type;
        }

        #endregion

        #region Public Properties

        /// <summary>
        /// Gets the original SQL text from which this token was extracted.
        /// </summary>
        public string SourceText { get; }

        /// <summary>
        /// Gets the zero-based starting position of the token within
        /// <see cref="SourceText"/>.
        /// </summary>
        public int StartIndex { get; }

        /// <summary>
        /// Gets the number of characters contained in the token.
        /// </summary>
        public int Length { get; }

        /// <summary>
        /// Gets the textual content represented by this token.
        /// </summary>
        /// <remarks>
        /// The value is calculated from <see cref="SourceText"/>,
        /// <see cref="StartIndex"/>, and <see cref="Length"/>.
        /// No additional copy of the token text is stored.
        /// </remarks>
        public string Text => this.SourceText.Substring(this.StartIndex, this.Length);

        public virtual string Content => this.Text;

        /// <summary>
        /// Gets the lexical type assigned to the token.
        /// </summary>
        public SqlTokenType Type { get; }

        #endregion

        /// <summary>
        /// Gets a string containing <see cref="Text"/> along with its
        /// bounds in <see cref="SourceText"/>.
        /// </summary>
        public override string ToString()
        {
            return this.Text;
        }
    }
}
