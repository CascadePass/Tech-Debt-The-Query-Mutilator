using System;

namespace QueryMutilator.Core.SQL.Tokenization
{
    public class SqlKeywordToken : SqlToken
    {
        public SqlKeywordToken(string sourceText, int startIndex, int length) : base(sourceText, startIndex, length, SqlTokenType.KeyWord)
        {
            if (!Enum.TryParse<SqlKeyword>(this.Text, true, out SqlKeyword word))
            {
                throw new InvalidOperationException($"{this.Text}");
            }

            this.Keyword = word;
        }

        public SqlKeyword Keyword { get; }
    }
}
