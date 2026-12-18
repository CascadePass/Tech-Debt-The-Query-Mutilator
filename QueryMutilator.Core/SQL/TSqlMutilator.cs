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
            WhitespaceMutilator whitespaceMutilator = new(new(this.Seed.Value));
            return whitespaceMutilator.Compress(code);
        }

        public string AddUnnecessaryWhitespace(string code)
        {
            WhitespaceMutilator whitespaceMutilator = new(new(this.Seed.Value));
            return whitespaceMutilator.Expand(code);
        }

        public override string Mutilate(string code)
        {
            throw new NotImplementedException();
        }
    }
}
