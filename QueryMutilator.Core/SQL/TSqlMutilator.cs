using QueryMutilator.Core.Randomness;
using System;

namespace QueryMutilator.Core.SQL
{
    public class TSqlMutilator : CodeMutilator
    {
        #region Constructors

        public TSqlMutilator() : base(new TextGenerator(new RandomProvider()), ScriptingLanguage.TSQL)
        {
            // This constructor should be avoided when deterministic generation is required.
        }

        public TSqlMutilator(TextGenerator textGenerator) : base(textGenerator, ScriptingLanguage.TSQL)
        {
        }

        #endregion

        public override string Mutilate(string code)
        {
            throw new NotImplementedException();
        }
    }
}
