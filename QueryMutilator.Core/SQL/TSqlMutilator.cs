using QueryMutilator.Core.Randomness;
using QueryMutilator.Core.SQL.Tokenization;
using System;
using System.Text;

namespace QueryMutilator.Core.SQL
{
    public class TSqlMutilator : CodeMutilator
    {
        #region Constructors

        public TSqlMutilator() : base(new SyntheticTextGenerator(new RandomProvider()), ScriptingLanguage.TSQL)
        {
            // This constructor should be avoided when deterministic generation is required.
        }

        public TSqlMutilator(SyntheticTextGenerator textGenerator) : base(textGenerator, ScriptingLanguage.TSQL)
        {
        }

        #endregion

        public string RemoveUnnecessaryWhitespace(string code)
        {
            WhitespaceMutilator whitespaceMutilator = new(this.TextGenerator);
            return whitespaceMutilator.Compress(code);
        }

        public string AddUnnecessaryWhitespace(string code)
        {
            WhitespaceMutilator whitespaceMutilator = new(this.TextGenerator);
            return whitespaceMutilator.Expand(code);
        }

        public string RemoveComments(string code)
        {
            ArgumentNullException.ThrowIfNull(code);

            var tokens = new SqlTokenizer().Tokenize(code);

            StringBuilder result = new();

            foreach (var token in tokens)
            {
                if (token.Type == SqlTokenType.Comment)
                {
                    result.Append(' ');
                }
                else
                {
                    result.Append(token.Text);
                }
            }

            return result.ToString();
        }

        //public string RemoveComments(string code)
        //{
        //    StringBuilder stringBuilder = new();
        //    SqlTokenizer tokenizer = new();
        //    var tokens = tokenizer.Tokenize(code);

        //    for(int i = 0; i < tokens.Count; i++)
        //    {
        //        var token = tokens[i];
        //        bool skip = token.Type == SqlTokenType.Comment;

        //        if (token.Type == SqlTokenType.Whitespace && i > 0)
        //        {
        //            var previous = tokens[i - 1];

        //            if (previous.Type == SqlTokenType.Comment && previous.Text.StartsWith("--"))
        //            {
        //                stringBuilder.Append(' ');
        //                skip = true;
        //            }
        //        }

        //        if (skip)
        //        {
        //            continue;
        //        }

        //        stringBuilder.Append(token.Text);
        //    }

        //    return stringBuilder.ToString();
        //}

        public override string Mutilate(string code)
        {
            throw new NotImplementedException();
        }
    }
}
