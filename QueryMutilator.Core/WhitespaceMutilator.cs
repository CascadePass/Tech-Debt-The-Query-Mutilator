using System;

namespace QueryMutilator.Core
{
    public class WhitespaceMutilator : CodeMutilator
    {
        #region Constructors

        public WhitespaceMutilator(ScriptingLanguage language) : base(language)
        {
            // This constructor should be avoided when deterministic generation is required.
            this.Reset();
        }

        public WhitespaceMutilator(int? seed, ScriptingLanguage language) : base(seed, language)
        {
            this.Reset();
        }

        public WhitespaceMutilator(TextGenerator textGenerator, ScriptingLanguage language) : base(textGenerator, language)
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
            throw new NotImplementedException();
        }

        public string Expand(string code)
        {
            throw new NotImplementedException();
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
