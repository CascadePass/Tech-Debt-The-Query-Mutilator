using QueryMutilator.App.Infrastructure;
using QueryMutilator.Core;
using System;
using System.Windows.Input;

namespace QueryMutilator.App
{
    public sealed class QueryMutilationDescriptor
    {
        public QueryMutilationDescriptor(
            string title,
            string description,
            string glyph,
            CodeMutilator mutilator,
            Func<string, string> transform,
            Workspace workspace)
        {
            this.Title = title;
            this.Description = description;
            this.Glyph = glyph;
            this.Mutilator = mutilator;

            this.Command = new DelegateCommand(() =>
            {
                workspace.Query = transform(workspace.Query);
            });
        }

        public string Title { get; }

        public string Description { get; }

        public string Glyph { get; }

        public CodeMutilator Mutilator { get; }

        public ICommand Command { get; }

        public bool RequiresSchemaKnowledge { get; set; }
    }
}
