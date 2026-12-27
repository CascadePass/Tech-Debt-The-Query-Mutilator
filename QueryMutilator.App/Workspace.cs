using QueryMutilator.App.Infrastructure;

namespace QueryMutilator.App
{
    public class Workspace : ViewModel
    {
        #region Private Fields

        private string query;
        private bool isBusy;
        private StatusMessage statusMessage;
        private TechDebtCommands commands;

        #endregion

        #region Constructor

        public Workspace()
        {
            this.Query = "\r\n--Basic Test Query\r\n\r\nSelect\r\n\t*\r\nFrom\r\n\tsys.objects /* Internal view listing database structural contents */;\r\n";
        }

        #endregion

        #region Public Properties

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
