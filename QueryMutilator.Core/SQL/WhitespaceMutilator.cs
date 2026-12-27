using QueryMutilator.Core.SQL.Tokenization;
using System;
using System.Text;

namespace QueryMutilator.Core.SQL
{
    public class WhitespaceMutilator : CodeMutilator
    {
        #region Constructors

        public WhitespaceMutilator() : base((int?)null, ScriptingLanguage.TSQL)
        {
            this.Reset();
        }

        public WhitespaceMutilator(SyntheticTextGenerator textGenerator) : base(textGenerator, ScriptingLanguage.TSQL)
        {
            this.Reset();
        }

        #endregion

        #region Properties

        public bool RemoveWhitespaceFirst { get; set; }

        public bool ExpandWhitespace { get; set; }

        public double ProbabilityOfNewline { get; set; }

        public double ProbabilityOfExtraneousSpace { get; set; }

        public double ProbabilityOfTab { get; set; }

        public double ProbabilityOfTabStorm { get; set; }

        public int TabStormLength { get; set; }

        #endregion

        #region Methods

        public void Reset()
        {
            this.RemoveWhitespaceFirst = true;
            this.ExpandWhitespace = true;

            this.ProbabilityOfNewline = 5D;
            this.ProbabilityOfExtraneousSpace = 30D;
            this.ProbabilityOfTab = 10D;
            this.ProbabilityOfTabStorm = 5D;
            this.TabStormLength = 5;
        }

        public string Compress(string code)
        {
            #region Sanity Checks

            ArgumentNullException.ThrowIfNull(code);

            if (string.IsNullOrWhiteSpace(code))
            {
                return string.Empty;
            }

            #endregion

            var tokens = new SqlTokenizer().Tokenize(code);

            StringBuilder result = new();

            for (int i = 0; i < tokens.Count; i++)
            {
                var token = tokens[i];

                if (token.Type != SqlTokenType.Whitespace)
                {
                    result.Append(token.Text);
                    continue;
                }

                // Don't preserve leading or trailing whitespace.
                if (i == 0 || i == tokens.Count - 1)
                {
                    continue;
                }

                var nextToken = tokens[i + 1];
                if (nextToken.Text == ";")
                {
                    continue;
                }

                var previousToken = tokens[i - 1];

                if (previousToken.Type == SqlTokenType.Comment && previousToken.Text.StartsWith("--"))
                {
                    result.Append(Environment.NewLine);
                }
                else
                {
                    result.Append(' ');
                }
            }

            return result.ToString();
        }

        public string Expand(string code)
        {
            #region Sanity Checks

            ArgumentNullException.ThrowIfNull(code);

            if (string.IsNullOrWhiteSpace(code))
            {
                return string.Empty;
            }

            #endregion

            var tokens = new SqlTokenizer().Tokenize(code);

            StringBuilder result = new();

            foreach (var token in tokens)
            {
                result.Append(token.Text);

                if (this.TextGenerator.Maybe(this.ProbabilityOfNewline))
                {
                    result.Append(Environment.NewLine);
                }

                if (this.TextGenerator.Maybe(this.ProbabilityOfExtraneousSpace))
                {
                    result.Append(' ');
                }

                if (this.TextGenerator.Maybe(this.ProbabilityOfTabStorm))
                {
                    for (int i = 0; i < this.TextGenerator.RandomProvider.GetNumber(1, this.TabStormLength); i++)
                    {
                        result.Append('\t');
                    }
                } else if (this.TextGenerator.Maybe(this.ProbabilityOfTab))
                {
                    result.Append('\t');
                }
            }

            return result.ToString();
        }

        public override string Mutilate(string code)
        {
            string result = code;

            if (this.RemoveWhitespaceFirst)
            {
                result = this.Compress(result);
            }

            if (this.ExpandWhitespace)
            {
                result = this.Expand(result);
            }

            return result;
        }

        #endregion
    }
}
