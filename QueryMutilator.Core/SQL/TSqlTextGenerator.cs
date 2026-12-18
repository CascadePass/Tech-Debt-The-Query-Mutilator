using QueryMutilator.Core.Randomness;
using System;
using System.Text;

namespace QueryMutilator.Core.SQL
{
    public class TSqlTextGenerator : SyntheticTextGenerator
    {
        public TSqlTextGenerator(IRandomProvider randomProvider) : base(randomProvider)
        {
        }

        public string MaybeStatementTerminator(SqlStatementTerminatorOptions terminatorDetails)
        {
            ArgumentNullException.ThrowIfNull(terminatorDetails);

            return this.Maybe(terminatorDetails.Probability) ? this.GenerateStatementTerminator(terminatorDetails) : string.Empty;
        }

        public string MaybeSetStatement(TSqlTogglableSetOptions setOption, bool enable, int odds)
        {
            return this.Maybe(odds) ? this.GenerateSetStatement(setOption, enable) : string.Empty;
        }

        public string GenerateNOP()
        {
            throw new NotImplementedException();
        }

        public string GenerateStatementTerminator(SqlStatementTerminatorOptions terminatorDetails)
        {
            ArgumentNullException.ThrowIfNull(terminatorDetails);

            StringBuilder result = new();

            result.Append(';');

            if (terminatorDetails.IncludeGoStatement)
            {
                result.Append(terminatorDetails.WhitespacePreceedingGoStatement);
                result.Append($"{Environment.NewLine}GO");
            }

            return result.ToString();
        }

        public string GenerateSetStatement(TSqlTogglableSetOptions setOption, bool enable)
        {
            string optionValue = enable ? "ON" : "OFF";
            return $"SET {setOption} {optionValue};";
        }

        public string GenerateRandomIdentifier(int length)
        {
            if (length <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(length), "Length must be greater than zero.");
            }

            throw new NotImplementedException();
        }
    }
}
