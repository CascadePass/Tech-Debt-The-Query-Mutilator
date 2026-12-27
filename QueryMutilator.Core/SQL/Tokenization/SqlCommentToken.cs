namespace QueryMutilator.Core.SQL.Tokenization
{
    public class SqlCommentToken : SqlToken
    {
        public SqlCommentToken(string sourceText, int startIndex, int length) : base(sourceText, startIndex, length, SqlTokenType.Comment)
        {
            this.Syntax = this.DetermineSyntax();
        }

        public SqlCommentToken(string sourceText, int startIndex, int length, CommentSyntax syntax) : base(sourceText, startIndex, length, SqlTokenType.Comment)
        {
            this.Syntax = this.DetermineSyntax();
        }

        public CommentSyntax Syntax { get; }

        public override string Content
        {
            get
            {
                if (this.Syntax == CommentSyntax.MultiLine)
                {
                    return this.SourceText.Substring(this.StartIndex + 2, this.Length - 4);
                }

                if (this.Syntax == CommentSyntax.SingleLine)
                {
                    return this.SourceText.Substring(this.StartIndex + 2, this.Length - 2);
                }

                return this.Text;
            }
        }

        internal CommentSyntax DetermineSyntax()
        {
            if (this.Text.StartsWith("--"))
            {
                return CommentSyntax.SingleLine;
            }

            if (this.Text.StartsWith("/*"))
            {
                return CommentSyntax.MultiLine;
            }

            return CommentSyntax.Unspecified;
        }
    }
}
