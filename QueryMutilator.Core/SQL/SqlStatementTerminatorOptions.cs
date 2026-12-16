using QueryMutilator.Core.Randomness;

namespace QueryMutilator.Core.SQL
{
    public class SqlStatementTerminatorOptions : GeneratedTextOptionsBase
    {
        #region Constructors

        public SqlStatementTerminatorOptions(int odds) : base(odds)
        {
        }

        public SqlStatementTerminatorOptions(int odds, bool includeGoStatement) : base(odds)
        {
            this.IncludeGoStatement = includeGoStatement;
        }

        #endregion

        /// <summary>
        /// Gets or sets a flag indicating whether to include a GO statement after the statement terminator.
        /// </summary>
        /// <remarks>
        /// GO is not a T-SQL statement, but rather a batch separator recognized by certain SQL Server tools.
        /// Including it can affect how scripts are executed in different environments.  Leave this false
        /// when you want to generate ANSI SQL.
        /// </remarks>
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
