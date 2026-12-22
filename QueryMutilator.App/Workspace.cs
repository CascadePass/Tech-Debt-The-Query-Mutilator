using QueryMutilator.App.Infrastructure;
using QueryMutilator.Core.SQL;
using System.Windows.Input;

namespace QueryMutilator.App
{
    public class Workspace : ViewModel
    {
        #region Private Fields

        private string query;
        private bool isBusy;

        #endregion

        #region Constructor

        public Workspace()
        {
            this.query = "\r\n--Basic Test Query\r\n\r\nSelect\r\n\t*\r\nFrom\r\n\tsys.objects /* Internal MS View listing database objects */;\r\n";
        }

        #endregion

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

        #region Commands

        public ICommand RemoveWhitespaceCommand => new DelegateCommand(this.RemoveWhitespace);

        public ICommand AddWhitespaceCommand => new DelegateCommand(this.AddWhitespace);

        public ICommand RemoveCommentsCommand => new DelegateCommand(this.RemoveComments);

        public ICommand AddCommentsCommand => new DelegateCommand(this.AddComments);

        #endregion

        public void RemoveWhitespace()
        {
            TSqlMutilator mutilator = new();
            this.Query = mutilator.RemoveUnnecessaryWhitespace(this.Query);
        }

        public void AddWhitespace()
        {
            TSqlMutilator mutilator = new();
            this.Query = mutilator.AddUnnecessaryWhitespace(this.Query);
        }

        public void RemoveComments()
        {
            TSqlMutilator mutilator = new();
            this.Query = mutilator.RemoveComments(this.Query);
        }

        public void AddComments()
        {
            CommentMutilator mutilator = new(Core.ScriptingLanguage.TSQL);
            this.Query = mutilator.AddComments(this.Query);
        }
    }
}
