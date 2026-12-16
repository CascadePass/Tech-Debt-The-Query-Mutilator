using QueryMutilator.Core.Randomness;

namespace QueryMutilator.Core.SQL
{
    public class CommentOptions : GeneratedTextOptionsBase
    {
        #region Constructors

        public CommentOptions(int odds) : base(odds)
        {
        }

        public CommentOptions(int odds, CommentSyntax commentSyntax) : base(odds)
        {
            this.CommentSyntax = commentSyntax;
        }

        public CommentOptions(int odds, string commentText, CommentSyntax commentSyntax) : base(odds)
        {
            this.CommentText = commentText;
            this.CommentSyntax = commentSyntax;
        }

        #endregion

        public string CommentText { get; set; }

        public CommentSyntax CommentSyntax { get; set; }

        public static CommentOptions Generate(RandomProvider randomProvider, int odds, int minimumLength, int maximumLength)
        {
            CommentSyntax commentSyntax = randomProvider.GetBool() ? CommentSyntax.SingleLine : CommentSyntax.MultiLine;
            string commentText = randomProvider.GetString(randomProvider.GetNumber(minimumLength, maximumLength));
            return new CommentOptions(odds, commentText, commentSyntax);
        }
    }
}
