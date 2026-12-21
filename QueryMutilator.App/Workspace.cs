using QueryMutilator.App.Infrastructure;
using QueryMutilator.Core.SQL;
using System.Windows.Input;

namespace QueryMutilator.App
{
    public class Workspace : ViewModel
    {
        #region Private Fields

        private string sourceQuery;
        private string generatedQuery;
        private bool isBusy;

        #endregion

        #region Constructor

        public Workspace()
        {
            this.sourceQuery = "\r\n--Basic Test Query\r\n\r\nSelect\r\n\t*\r\nFrom\r\n\tsys.objects /* Internal MS View listing database objects */;\r\n";
        }

        #endregion

        public string SourceQuery
        {
            get => this.sourceQuery;
            set => this.SetPropertyValue(ref this.sourceQuery, value, nameof(this.SourceQuery));
        }

        public string GeneratedQuery
        {
            get => this.generatedQuery;
            set => this.SetPropertyValue(ref this.generatedQuery, value, nameof(this.GeneratedQuery));
        }

        public bool IsBusy
        {
            get => this.isBusy;
            set => this.SetPropertyValue(ref this.isBusy, value, nameof(this.IsBusy));
        }

        #region Commands

        public ICommand RemoveWhitespaceCommand => new DelegateCommand(this.RemoveWhitespace);

        public ICommand AddWhitespaceCommand => new DelegateCommand(this.AddWhitespace);

        public ICommand RemoveCommentsCommand => new DelegateCommand(this.RemoveComments);

        #endregion

        public void RemoveWhitespace()
        {
            TSqlMutilator mutilator = new();
            this.GeneratedQuery = mutilator.RemoveUnnecessaryWhitespace(this.SourceQuery);
        }

        public void AddWhitespace()
        {
            TSqlMutilator mutilator = new();
            this.GeneratedQuery = mutilator.AddUnnecessaryWhitespace(this.SourceQuery);
        }

        public void RemoveComments()
        {
            TSqlMutilator mutilator = new();
            this.GeneratedQuery = mutilator.RemoveComments(this.SourceQuery);
        }
    }
}
