using System;

namespace QueryMutilator.Core
{
    public abstract class CodeMutilator
    {
        public CodeMutilator(TextGenerator textGenerator, ScriptingLanguage language)
        {
            ArgumentNullException.ThrowIfNull(textGenerator);

            this.TextGenerator = textGenerator;
            this.Language = language;
        }

        public TextGenerator TextGenerator { get; }

        public ScriptingLanguage Language { get; }

        public virtual string MaybeComment(CommentOptions commentDetails)
        {
            ArgumentNullException.ThrowIfNull(commentDetails, nameof(commentDetails));

            if (!this.Language.AreCommentsAllowed)
            {
                return string.Empty;
            }

            if (!this.TextGenerator.RandomProvider.GetBool(commentDetails.Odds))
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
