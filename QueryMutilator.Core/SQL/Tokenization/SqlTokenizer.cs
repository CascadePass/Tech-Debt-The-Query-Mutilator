using System;
using System.Collections.Generic;
using System.Linq;

namespace QueryMutilator.Core.SQL.Tokenization
{
    public class SqlTokenizer
    {
        #region Constructors

        public SqlTokenizer() { }

        public SqlTokenizer(string sqlText)
        {
            this.Tokenize(sqlText);
        }

        #endregion

        public string SqlText { get; private set; }

        public List<SqlToken> Tokens { get; private set; }

        public SqlToken this[int index] => this.Tokens[index];

        public List<SqlToken> Tokenize(string sql)
        {
            ArgumentNullException.ThrowIfNull(sql);

            List<SqlToken> tokens = [];
            this.SqlText = sql;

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
                else if (c == '(' || c == ')' || c == ';' || c == ',')
                {
                    tokenType = SqlTokenType.Punctuation;
                    i++;
                }
                else
                {
                    tokenType = SqlTokenType.Text;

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

                var token = this.CreateToken(start, i - start, tokenType, tokens);
                tokens.Add(token);
            }

            return this.Tokens = tokens;
        }

        internal SqlToken CreateToken(int beginPosition, int length, SqlTokenType requestedTokenType, IList<SqlToken> tokens)
        {
            var text = this.SqlText.Substring(beginPosition, length);
            var foundTokenType = SqlTokenizer.DetermineTokenType(text);

            switch (foundTokenType)
            {
                case SqlTokenType.Identifier:
                    var previous = tokens.OfType<SqlKeywordToken>().LastOrDefault();
                    var name = new SqlIdentifierToken(this.SqlText, beginPosition, length, previous);

                    return name;

                case SqlTokenType.Comment:
                    return new SqlCommentToken(this.SqlText, beginPosition, length);

                case SqlTokenType.KeyWord:
                    return new SqlKeywordToken(this.SqlText, beginPosition, length);
            }

            return new(this.SqlText, beginPosition, length, requestedTokenType);
        }

        internal static SqlTokenType DetermineTokenType(string text)
        {
            if (Enum.TryParse<SqlKeyword>(text, true, out var keyword) && Enum.IsDefined(keyword))
            {
                return SqlTokenType.KeyWord;
            }

            if (SqlTokenizer.IsRegularIdentifier(text))
            {
                return SqlTokenType.Identifier;
            }

            return SqlTokenType.Text;
        }

        internal static bool IsRegularIdentifier(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return false;
            }

            char first = text[0];

            if (!char.IsLetter(first) && first != '_' && first != '@' && first != '#')
            {
                return false;
            }

            for (int i = 1; i < text.Length; i++)
            {
                char c = text[i];

                if (!char.IsLetterOrDigit(c) &&
                    c != '_' &&
                    c != '@' &&
                    c != '#' &&
                    c != '$')
                {
                    return false;
                }
            }

            return true;
        }

        public void Clear()
        {
            this.SqlText = null;
            this.Tokens = [];
        }
    }
}
