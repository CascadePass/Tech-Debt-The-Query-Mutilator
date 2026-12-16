using System;
using System.Collections.Generic;

namespace QueryMutilator.Core.SQL.Tokenization
{
    public class SqlTokenizer
    {
        public List<SqlToken> Tokenize(string sql)
        {
            #region Sanity Checks

            ArgumentNullException.ThrowIfNull(sql, nameof(sql));

            #endregion

            List<SqlToken> tokens = [];

            #region Optimizations

            // See Assumption.Tests -> StringAssumptionTests.cs
            // BCL methods (string.IsNullOrEmpty, IsNullOrWhiteSpace)
            // are faster than searching manually.  So, this method
            // uses them to short-circuit the loop when possible.

            if (string.IsNullOrEmpty(sql))
            {
                // Already tested for null, so it must be empty, and
                // most callers will expect an empty list from an empty
                // string.

                return tokens;
            }

            // At this point the SQL is entirely whitespace, callers
            // will get a single whitespace token.

            if (string.IsNullOrWhiteSpace(sql))
            {
                tokens.Add(new(sql, 0, sql.Length, SqlTokenType.Whitespace));
                return tokens;
            }

            #endregion


            SqlLexicalState state = SqlLexicalState.Normal;

            int positionWithinScript = 0;
            int positionWithinToken = 0;
            int currentTokenBeginPosition = 0;
            string openTokenChar = null;

            for(int i = 0; i < sql.Length; i++)
            {
                char c = sql[i];
                char next = i < sql.Length - 1 ? sql[i + 1] : (char)0;
                char prev = i > 0 ? sql[i - 1] : (char)0;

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
                            currentTokenBeginPosition = i;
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
                            currentTokenBeginPosition = i;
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
                            currentTokenBeginPosition = i;
                        }

                        break;
                }

                positionWithinScript += 1;
                positionWithinToken += 1;
            }

            if (currentTokenBeginPosition < sql.Length)
            {
                string text = sql.Substring(currentTokenBeginPosition, sql.Length - currentTokenBeginPosition);
                SqlTokenType type = string.IsNullOrWhiteSpace(text) ? SqlTokenType.Whitespace : SqlTokenType.Text;
                SqlToken finalToken = new(sql, currentTokenBeginPosition, sql.Length - currentTokenBeginPosition, type);
                tokens.Add(finalToken);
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

        internal static bool IsTokenBoundary(char c, SqlLexicalState state)
        {
            throw new NotImplementedException();
        }
    }
}
