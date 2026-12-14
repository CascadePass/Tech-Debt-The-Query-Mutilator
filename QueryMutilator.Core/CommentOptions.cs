namespace QueryMutilator.Core
{
    public class CommentOptions
    {
        #region Constructors

        public CommentOptions(int odds)
        {
            this.Odds = odds;
        }

        public CommentOptions(int odds, CommentSyntax commentSyntax)
        {
            this.Odds = odds;
            this.CommentSyntax = commentSyntax;
        }

        public CommentOptions(int odds, string commentText, CommentSyntax commentSyntax)
        {
            this.Odds = odds;
            this.CommentText = commentText;
            this.CommentSyntax = commentSyntax;
        }

        #endregion

        public int Odds { get; set; }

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
