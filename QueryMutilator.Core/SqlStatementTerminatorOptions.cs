namespace QueryMutilator.Core
{
    public class SqlStatementTerminatorOptions
    {
        #region Constructors

        public SqlStatementTerminatorOptions(int odds)
        {
            this.Odds = odds;
        }

        public SqlStatementTerminatorOptions(int odds, bool includeGoStatement)
        {
            this.Odds = odds;
            this.IncludeGoStatement = includeGoStatement;
        }

        #endregion

        public int Odds { get; set; }

        public bool IncludeGoStatement { get; set; }

        public string WhitespacePreceedingGoStatement { get; set; }

        public static SqlStatementTerminatorOptions Generate(RandomProvider randomProvider, int odds, bool includeGoStatement, int minWhitespaceLength, int maxWhitespaceLength)
        {
            int length = randomProvider.GetNumber(minWhitespaceLength, maxWhitespaceLength);
            string whitespace = randomProvider.GetString(length, CharacterType.Whitespace);

            return new SqlStatementTerminatorOptions(odds, includeGoStatement)
            {
                WhitespacePreceedingGoStatement = whitespace
            };
        }
    }
}
