using QueryMutilator.App.Infrastructure;
using QueryMutilator.Core;
using QueryMutilator.Core.SQL;
using System.Collections.ObjectModel;

namespace QueryMutilator.App
{
    public class Workspace : ViewModel
    {
        #region Private Fields

        /// <summary>
        /// Gets or sets the SQL script or query being edited.
        /// </summary>
        private string query;

        /// <summary>
        /// Gets or sets a busy flag indicating that the application
        /// is working.
        /// </summary>
        private bool isBusy;

        private StatusMessage statusMessage;

        /// <summary>
        /// Gets an immutable reference to the command layer.
        /// </summary>
        private TechDebtCommands commands;

        #endregion

        #region Constructor

        public Workspace()
        {
            this.Query = "\r\n--Basic Test Query\r\n\r\nSelect\r\n\t*\r\nFrom\r\n\tsys.objects /* Internal view listing database structural contents */;\r\n";

            this.Mutilations =
            [
                new QueryMutilationDescriptor(
                    "Remove Whitespace",
                    "Compresses unnecessary whitespace while preserving SQL syntax.",
                    TechDebtGlyph.RemoveWhitespace,
                    new WhitespaceMutilator(),
                    new WhitespaceMutilator().Compress,
                    this
                    ),

                new QueryMutilationDescriptor(
                    "Add Whitespace",
                    "Introduces unnecessary whitespace throughout the query.",
                    TechDebtGlyph.AddWhitespace,
                    new WhitespaceMutilator(),
                    new WhitespaceMutilator().Expand,
                    this
                    ),

                new QueryMutilationDescriptor(
                    "Remove Comments",
                    "Removes existing SQL comments.",
                    TechDebtGlyph.RemoveComments,
                    new CommentMutilator(ScriptingLanguage.TSQL),
                    new CommentMutilator(ScriptingLanguage.TSQL).RemoveComments,
                    this
                    ),

                new QueryMutilationDescriptor(
                    "Add Comments",
                    "Inserts questionable commentary throughout the query.",
                    TechDebtGlyph.AddComments,
                    new CommentMutilator(ScriptingLanguage.TSQL),
                    new CommentMutilator(ScriptingLanguage.TSQL).AddComments,
                    this
                    ),

                new QueryMutilationDescriptor(
                    "Subquery Explosion",
                    "Every column becomes a subquery.",
                    TechDebtGlyph.AddComments,
                    new CommentMutilator(ScriptingLanguage.TSQL),
                    new CommentMutilator(ScriptingLanguage.TSQL).AddComments,
                    this
                    ) { RequiresSchemaKnowledge = true },
            ];
        }

        #endregion

        #region Public Properties

        public ObservableCollection<QueryMutilationDescriptor> Mutilations { get; }

        public string Query
        {
            get => this.query;
            set => this.SetPropertyValue(ref this.query, value, nameof(this.Query));
        }

        public bool IsBusy
        {
            get => this.isBusy;
            set => this.SetPropertyValue(ref this.isBusy, value, nameof(this.IsBusy));
        }

        public StatusMessage Status
        {
            get => this.statusMessage;
            set => this.SetPropertyValue(ref this.statusMessage, value, nameof(this.Status));
        }

        public TechDebtCommands Commands => this.commands ??= new(this);

        #endregion
    }
}
