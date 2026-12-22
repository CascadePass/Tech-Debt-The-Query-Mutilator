using QueryMutilator.Core.SQL.Tokenization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace QueryMutilator.Core.SQL
{
    public class CommentMutilator : CodeMutilator
    {
        #region Constructors

        public CommentMutilator(SyntheticTextGenerator textGenerator) : base(textGenerator, ScriptingLanguage.TSQL)
        {
        }

        public CommentMutilator(ScriptingLanguage language) : base(language)
        {
        }

        public CommentMutilator(int? seed, ScriptingLanguage language) : base(seed, language)
        {
        }

        public CommentMutilator(SyntheticTextGenerator textGenerator, ScriptingLanguage language) : base(textGenerator, language)
        {
        }

        #endregion

        public IEnumerable<string> TeamFirstNames { get; set; }

        public IEnumerable<string> CommentTemplates { get; set; }

        public string RemoveComments(string code)
        {
            ArgumentNullException.ThrowIfNull(code);

            StringBuilder result = new();
            var tokens = new SqlTokenizer().Tokenize(code);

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

        public string AddComments(string code)
        {
            StringBuilder result = new();
            var tokens = new SqlTokenizer().Tokenize(code);

            foreach (var token in tokens)
            {
                if (this.TextGenerator.Maybe())
                {
                    result.Append(this.GenerateComment());
                }

                result.Append(token.Text);

                if (this.TextGenerator.Maybe())
                {
                    result.Append(this.GenerateComment());
                }
            }

            return result.ToString();
        }

        public override string Mutilate(string code)
        {
            throw new NotImplementedException();
        }

        public string GenerateComment()
        {
            this.RegisterDefaultComments();

            string template = this.TextGenerator.RandomProvider.Choose(this.CommentTemplates.ToArray());
            string result = template;

            if (this.TextGenerator.Maybe(10))
            {
                result = string.Empty;
            }

            if (result.Contains("{first name}"))
            {
                result = result.Replace("{first name}", this.TextGenerator.RandomProvider.Choose(this.TeamFirstNames.ToArray()));
            }

            var format = this.TextGenerator.RandomProvider.Choose(CommentSyntax.SingleLine, CommentSyntax.MultiLine);

            if (format == CommentSyntax.SingleLine)
            {
                string whitespace = this.TextGenerator.Maybe()
                    ? this.TextGenerator.RandomProvider.Choose(" ", "\t")
                    : string.Empty;

                result = $"--{whitespace}{result}{Environment.NewLine}";
            }
            else
            {
                result = $"/*{this.TextGenerator.MaybeWhitespace()}{result}{this.TextGenerator.MaybeWhitespace()}*/";
            }

            return result;
        }

        public void RegisterDefaultComments()
        {
            // This is temporary code until app configs are set up

            this.TeamFirstNames ??= [ "Forrest", "Sahale", "Snowman", "Bear Bear", ];

            List<string> templates = [];

            templates.Add("TODO: Verify this");
            templates.Add("This is no longer correct");
            templates.Add("See {first name} for updated definition");
            templates.Add("We changed this recently and I'm not sure it's right");
            templates.Add("Why are we doing this?");
            templates.Add("TODO: Verify this");
            templates.Add("FIXME: This was supposed to be temporary");
            templates.Add("HACK: Don't touch this");
            templates.Add("This is no longer correct");
            templates.Add("See {first name} for updated definition");
            templates.Add("Ask {first name} before changing this");
            templates.Add("{first name} said this was fine");
            templates.Add("{first name} knows why this works");
            templates.Add("We changed this recently and I'm not sure it's right");
            templates.Add("Why are we doing this?");
            templates.Add("DO NOT REMOVE");
            templates.Add("DO NOT MODIFY");
            templates.Add("This is intentional");
            templates.Add("This is probably unnecessary");
            templates.Add("This should never happen");
            templates.Add("This should always happen");
            templates.Add("Temporary workaround");
            templates.Add("Permanent temporary workaround");
            templates.Add("Legacy compatibility");
            templates.Add("Required for backwards compatibility");
            templates.Add("This fixes a production issue");
            templates.Add("This fixes an issue we no longer understand");
            templates.Add("Removed previously, caused problems");
            templates.Add("Restored after the last deployment");
            templates.Add("Do not optimize");
            templates.Add("Performance optimization");
            templates.Add("Performance regression workaround");
            templates.Add("This was faster in testing");
            templates.Add("This used to be faster");
            templates.Add("Avoiding a known SQL Server issue");
            templates.Add("Required by the reporting system");
            templates.Add("Required by downstream consumers");
            templates.Add("Business requirement");
            templates.Add("Per business request");
            templates.Add("Confirmed with business");
            templates.Add("Business logic - do not change");
            templates.Add("See original requirements");
            templates.Add("See design document");
            templates.Add("Documentation pending");
            templates.Add("Documentation is out of date");
            templates.Add("See ticket for explanation");
            templates.Add("See email thread");
            templates.Add("Discussed in standup");
            templates.Add("Approved during code review");
            templates.Add("Reviewed by {first name}");
            templates.Add("Pending review by {first name}");
            templates.Add("Waiting for clarification");
            templates.Add("Needs additional testing");
            templates.Add("Tested manually");
            templates.Add("Works on my machine");
            templates.Add("Unable to reproduce");
            templates.Add("Edge case handling");
            templates.Add("Special case");
            templates.Add("Exception to the rule");
            templates.Add("Do not change the order");
            templates.Add("Order is important");
            templates.Add("Order should not matter");
            templates.Add("This depends on execution order");
            templates.Add("Must execute before the next statement");
            templates.Add("Must execute after the previous statement");
            templates.Add("Keep this in sync with the other procedure");
            templates.Add("Copied from the old implementation");
            templates.Add("Copied from production");
            templates.Add("Original author unknown");
            templates.Add("Nobody remembers why this is here");
            templates.Add("Historical reasons");
            templates.Add("Don't ask");
            templates.Add("Here be dragons");
            templates.Add("Magic happens here");
            templates.Add("Black magic");
            templates.Add("This is not a bug");
            templates.Add("This is a feature");
            templates.Add("Known issue");
            templates.Add("Known limitation");
            templates.Add("Expected behavior");
            templates.Add("Unexpected behavior");
            templates.Add("Results may vary");
            templates.Add("Further investigation required");
            templates.Add("Revisit after release");
            templates.Add("Cleanup in next sprint");
            templates.Add("Technical debt");
            templates.Add("Refactoring deferred");
            templates.Add("Optimization deferred");
            templates.Add("Not worth fixing");
            templates.Add("Low priority");
            templates.Add("High priority");
            templates.Add("Critical - do not modify");
            templates.Add("See {first name} if this breaks");
            templates.Add("{first name} requested this change");
            templates.Add("{first name} will explain later");
            templates.Add("Ask {first name} about the missing records");
            templates.Add("This seemed reasonable at the time");
            templates.Add("There was a reason for this");
            templates.Add("Probably safe to remove");
            templates.Add("Definitely do not remove");
            templates.Add("TODO: Figure out what this does");
            templates.Add("TODO: Add meaningful comment");

            this.CommentTemplates ??= templates;
        }
    }
}
