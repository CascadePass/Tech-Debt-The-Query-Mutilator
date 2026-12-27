namespace QueryMutilator.Core.SQL.Tokenization
{
    public class SqlIdentifierToken : SqlToken
    {
        #region Constructors

        public SqlIdentifierToken(string sourceText, int startIndex, int length, SqlKeywordToken previous) : base(sourceText, startIndex, length, SqlTokenType.Identifier)
        {
            this.Syntax = this.DetermineSyntax();
            this.PreviousKeyword = previous;
        }

        public SqlIdentifierToken(string sourceText, int startIndex, int length, IdentifierSyntax syntax, SqlKeywordToken previous) : base(sourceText, startIndex, length, SqlTokenType.Identifier)
        {
            this.Syntax = syntax;
            this.PreviousKeyword = previous;
        }

        #endregion

        public IdentifierSyntax Syntax { get; }

        public SqlKeywordToken PreviousKeyword { get; }

        public override string Content
        {
            get
            {
                return this.Syntax switch
                {
                    IdentifierSyntax.Bracketed =>
                        this.Text.Substring(1, this.Length - 2)
                            .Replace("]]", "]"),

                    IdentifierSyntax.Quoted =>
                        this.Text.Substring(1, this.Length - 2)
                            .Replace("\"\"", "\""),

                    _ => this.Text
                };
            }
        }

        public bool IsMultiPart => this.Content.Contains('.');

        internal IdentifierSyntax DetermineSyntax()
        {
            if (this.Text.StartsWith('[') && this.Text.EndsWith(']'))
            {
                return IdentifierSyntax.Bracketed;
            }

            if (this.Text.StartsWith('"') && this.Text.EndsWith('"'))
            {
                return IdentifierSyntax.Quoted;
            }

            return IdentifierSyntax.Regular;
        }
    }
}
