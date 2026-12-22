using System;
using System.Collections.Generic;

namespace QueryMutilator.Core.SQL.Tokenization
{
    public class SqlTokenizer
    {
        public List<SqlToken> Tokenize(string sql)
        {
            ArgumentNullException.ThrowIfNull(sql);

            List<SqlToken> tokens = [];

            int i = 0;

            while (i < sql.Length)
            {
                int start = i;
                char c = sql[i];

                // Look ahead without reading beyond the input.
                char next = i + 1 < sql.Length ? sql[i + 1] : '\0';

                SqlTokenType tokenType;

                if (c == 'N' && next == '\'')
                {
                    tokenType = SqlTokenType.StringLiteral;
                    i += 2;

                    while (i < sql.Length)
                    {
                        if (sql[i] == '\'')
                        {
                            if (i + 1 < sql.Length &&
                                sql[i + 1] == '\'')
                            {
                                i += 2;
                                continue;
                            }

                            i++;
                            break;
                        }

                        i++;
                    }
                }
                else  if (char.IsWhiteSpace(c))
                {
                    tokenType = SqlTokenType.Whitespace;

                    while (i < sql.Length && char.IsWhiteSpace(sql[i]))
                    {
                        i++;
                    }
                }
                else if (c == '-' && next == '-')
                {
                    // Single-line comment
                    tokenType = SqlTokenType.Comment;

                    i += 2;

                    while (i < sql.Length &&
                           sql[i] != '\r' &&
                           sql[i] != '\n')
                    {
                        i++;
                    }
                }
                else if (c == '/' && next == '*')
                {
                    // Block comment, including nested comments.
                    tokenType = SqlTokenType.Comment;

                    i += 2;

                    int depth = 1;

                    while (i < sql.Length && depth > 0)
                    {
                        if (i + 1 < sql.Length &&
                            sql[i] == '/' &&
                            sql[i + 1] == '*')
                        {
                            depth++;
                            i += 2;
                        }
                        else if (i + 1 < sql.Length &&
                                 sql[i] == '*' &&
                                 sql[i + 1] == '/')
                        {
                            depth--;
                            i += 2;
                        }
                        else
                        {
                            i++;
                        }
                    }
                }
                else if (c == '\'')
                {
                    tokenType = SqlTokenType.StringLiteral;
                    i++;

                    while (i < sql.Length)
                    {
                        if (sql[i] == '\'')
                        {
                            if (i + 1 < sql.Length &&
                                sql[i + 1] == '\'')
                            {
                                i += 2;
                                continue;
                            }

                            i++;
                            break;
                        }

                        i++;
                    }
                }
                else if (c == '[' || c == '"')
                {
                    tokenType = SqlTokenType.Identifier;

                    char closingChar = c == '[' ? ']' : '"';

                    i++;

                    while (i < sql.Length)
                    {
                        if (sql[i] == closingChar)
                        {
                            if (i + 1 < sql.Length &&
                                sql[i + 1] == closingChar)
                            {
                                i += 2;
                                continue;
                            }

                            i++;
                            break;
                        }

                        i++;
                    }
                }
                else
                {
                    tokenType = SqlTokenType.Instruction;

                    while (i < sql.Length)
                    {
                        char current = sql[i];
                        char following = i + 1 < sql.Length
                            ? sql[i + 1]
                            : '\0';

                        if (char.IsWhiteSpace(current) ||
                            current == '\'' ||
                            current == '[' ||
                            current == '"' ||
                            (current == 'N' && following == '\'') ||
                            (current == '-' && following == '-') ||
                            (current == '/' && following == '*'))
                        {
                            break;
                        }

                        i++;
                    }
                }

                tokens.Add(new SqlToken(
                    sql,
                    start,
                    i - start,
                    tokenType));
            }

            return tokens;
        }

        internal static void AddToken(List<SqlToken> tokens, string sql, int beginPosition, int length, SqlTokenType tokenType)
        {
            tokens.Add(new(sql, beginPosition, length, tokenType));
        }
    }
}
