using System;
using System.Text;

namespace QueryMutilator.Core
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

        public string MaybeStatementTerminator(SqlStatementTerminatorOptions terminatorDetails)
        {
            if (!this.TextGenerator.RandomProvider.GetBool(terminatorDetails.Odds))
            {
                return string.Empty;
            }

            StringBuilder result = new();

            result.Append(';');

            if (terminatorDetails.IncludeGoStatement)
            {
                result.Append(terminatorDetails.WhitespacePreceedingGoStatement);
                result.Append($"{Environment.NewLine}GO");
            }

            return result.ToString();
        }

        public string GenerateRandomIdentifier(int length)
        {
            if (length <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(length), "Length must be greater than zero.");
            }

            throw new NotImplementedException();
        }

        public override string Mutilate(string code)
        {
            throw new NotImplementedException();
        }
    }
}
