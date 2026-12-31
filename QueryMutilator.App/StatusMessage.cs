using QueryMutilator.App.Infrastructure;
using System.Diagnostics;

namespace QueryMutilator.App
{
    [DebuggerDisplay("{Status}: {Message} ({Details})")]
    public class StatusMessage : Observable
    {
        #region Private Fields

        private string message;
        private string details;
        private OperationStatus status;
        private Glyph glyph;

        #endregion

        #region Constructors

        public StatusMessage(OperationStatus operationStatus)
        {
            this.Status = operationStatus;
            this.Message = operationStatus.ToString();

            //TODO: Assign default glyph
        }

        public StatusMessage(OperationStatus operationStatus, string displayMessage)
        {
            this.Status = operationStatus;
            this.Message = displayMessage;

            //TODO: Assign default glyph
        }

        public StatusMessage(OperationStatus operationStatus, string displayMessage, string messageDetails)
        {
            this.Status = operationStatus;
            this.Message = displayMessage;
            this.Details = messageDetails;

            //TODO: Assign default glyph
        }

        #endregion

        #region Properties

        public string Message
        {
            get => this.message;
            set => this.SetPropertyValue(ref this.message, value, nameof(this.Message));
        }

        public string Details
        {
            get => this.details;
            set => this.SetPropertyValue(ref this.details, value, nameof(this.Details));
        }

        public OperationStatus Status
        {
            get => this.status;
            set => this.SetPropertyValue(ref this.status, value, nameof(this.Status));
        }

        public Glyph Glyph
        {
            get => this.glyph;
            set => this.SetPropertyValue(ref this.glyph, value, nameof(this.Glyph));
        }

        #endregion
    }
}
