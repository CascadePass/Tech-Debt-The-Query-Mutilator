using System;
using System.Collections.Generic;
using System.Text;

namespace QueryMutilator.Core.Parser
{
    public enum SqlLexicalState
    {
        Normal,
     
        StringLiteral,
        
        Identifier,
    }

    public enum SqlTokenType
    {
        Text,

        StringLiteral,

        Identifier,

        Whitespace,
    }

    public class SqlTokenizer
    {
        public List<SqlToken> Tokenize(string sql)
        {
            #region Sanity Checks

            ArgumentNullException.ThrowIfNull(sql, nameof(sql));

            if (string.IsNullOrEmpty(sql))
            {
                // Already tested for null, so it must be empty, and
                // most callers will expect an empty list from an empty
                // string.

                return [];
            }

            // At this point it's still possible the SQL is entirely
            // whitespace, callers will get a single whitespace token.

            // See Assumption.Tests -> StringAssumptionTests.cs
            // Calling IsNullOrWhiteSpace is much slower than testing
            // char by char.  This seems like a good place to optimize
            // by returning a list with a single item if the BCL says
            // it's white space, but it's actually faster to loop.

            #endregion

            List<SqlToken> tokens = [];

            SqlLexicalState state = SqlLexicalState.Normal;

            int positionWithinScript = 0;
            int positionWithinToken = 0;
            string openTokenChar = null;

            foreach (char c in sql)
            {
                switch (state)
                {
                    case SqlLexicalState.Normal:
                        if (c == '\'')
                        {
                            state = SqlLexicalState.StringLiteral;
                        }
                        else if (c == '"' || c == '[')
                        {
                            state = SqlLexicalState.Identifier;
                            positionWithinToken = 0;
                            openTokenChar = c.ToString();
                        }

                        break;
 
                    case SqlLexicalState.StringLiteral:
                        if (c == '\'')
                        {
                            state = SqlLexicalState.Normal;

                            SqlToken token = new SqlToken(
                                fullText: sql,
                                startIndex: positionWithinScript - positionWithinToken,
                                length: positionWithinToken + 1,
                                type: SqlTokenType.StringLiteral);

                            tokens.Add(token);
                        }

                        break;
                    
                    case SqlLexicalState.Identifier:
                        bool isValidClosingChar = SqlTokenizer.IsValidClosingChar(openTokenChar, c);

                        if (isValidClosingChar)
                        {
                            state = SqlLexicalState.Normal;
                            openTokenChar = null;

                            SqlToken token = new SqlToken(
                                fullText: sql,
                                startIndex: positionWithinScript - positionWithinToken,
                                length: positionWithinToken + 1,
                                type: SqlTokenType.Identifier);

                            tokens.Add(token);
                        }

                        break;
                }

                positionWithinScript += 1;
                positionWithinToken += 1;
            }

            return tokens;
        }

        internal static bool IsValidClosingChar(string openingChar, char potentialClosingChar)
        {
            if (openingChar == "\"")
            {
                return potentialClosingChar == '"';
            }
            else if (openingChar == "[")
            {
                return potentialClosingChar == ']';
            }

            return false;
        }
    }

    public class SqlToken
    {
        public SqlToken(string fullText, int startIndex, int length, SqlTokenType type)
        {
            #region Sanity Checks

            ArgumentNullException.ThrowIfNullOrWhiteSpace(fullText, nameof(fullText));

            if(startIndex < 0 || startIndex >= fullText.Length)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(startIndex),
                    $"startIndex must be between 0 and {fullText.Length - 1}.");
            }

            #endregion

            this.FullText = fullText;
            this.StartIndex = startIndex;
            this.Length = length;
            this.Type = type;
        }

        public string FullText { get; }

        public int StartIndex { get; }

        public int Length { get; }

        public string Text => this.FullText.Substring(this.StartIndex, this.Length);

        public SqlTokenType Type { get; }
    }
}
