using QueryMutilator.Core.Randomness;
using QueryMutilator.Core.SQL;
using System;

namespace QueryMutilator.Core
{
    public abstract class CodeMutilator : IRandomParticipant
    {
        #region Constructors

        public CodeMutilator(ScriptingLanguage language)
        {
            // This constructor should be avoided when deterministic generation is required.
            this.TextGenerator = new SyntheticTextGenerator(new RandomProvider());
            this.Language = language;
        }

        public CodeMutilator(int? seed, ScriptingLanguage language)
        {
            this.TextGenerator = new SyntheticTextGenerator(new RandomProvider(seed));
            this.Language = language;
        }

        public CodeMutilator(SyntheticTextGenerator textGenerator, ScriptingLanguage language)
        {
            ArgumentNullException.ThrowIfNull(textGenerator);

            this.TextGenerator = textGenerator;
            this.Language = language;
        }

        #endregion

        public SyntheticTextGenerator TextGenerator { get; }

        public ScriptingLanguage Language { get; }

        public SeedInformation Seed => this.TextGenerator.Seed;

        public virtual string MaybeComment(CommentOptions commentDetails)
        {
            ArgumentNullException.ThrowIfNull(commentDetails, nameof(commentDetails));

            if (!this.Language.AreCommentsAllowed)
            {
                return string.Empty;
            }

            if (!this.TextGenerator.RandomProvider.GetBool(commentDetails.Probability))
            {
                return string.Empty;
            }

            CommentSyntax effectiveCommentSyntax = this.GetEffectiveCommentSyntax(commentDetails);

            if (effectiveCommentSyntax == CommentSyntax.SingleLine)
            {
                return $"-- {commentDetails.CommentText}{Environment.NewLine}";
            }

            return $"/* {commentDetails.CommentText} */";
        }

        public abstract string Mutilate(string code);

        internal CommentSyntax GetEffectiveCommentSyntax(CommentOptions commentDetails)
        {
            CommentSyntax effectiveCommentSyntax = commentDetails.CommentSyntax;

            if (commentDetails.CommentSyntax == CommentSyntax.Unspecified)
            {
                effectiveCommentSyntax = this.TextGenerator.Maybe() ? CommentSyntax.SingleLine : CommentSyntax.MultiLine;
            }

            if (!this.Language.AreMultilineCommentsAllowed && effectiveCommentSyntax == CommentSyntax.MultiLine)
            {
                effectiveCommentSyntax = CommentSyntax.SingleLine;
            }

            return effectiveCommentSyntax;
        }
    }
}
