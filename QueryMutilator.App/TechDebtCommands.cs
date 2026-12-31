using Microsoft.Win32;
using QueryMutilator.App.Infrastructure;
using QueryMutilator.Core;
using QueryMutilator.Core.SQL;
using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Input;

namespace QueryMutilator.App
{
    public class TechDebtCommands : Observable
    {
        #region Constructor

        public TechDebtCommands(Workspace workspace)
        {
            ArgumentNullException.ThrowIfNull(workspace);

            this.Workspace = workspace;

            this.NewFileCommand = new DelegateCommand(this.NewFileImplementation);
            this.OpenFileCommand = new DelegateCommand(this.OpenFileImplementation);
            this.PromptAndOpenFileCommand = new DelegateCommand(this.PromptAndOpenFileImplementation);
            this.SaveFileCommand = new DelegateCommand(this.SaveFileImplementation);
            this.RemoveWhitespaceCommand = new DelegateCommand(this.RemoveWhitespace);
            this.AddWhitespaceCommand = new DelegateCommand(this.AddWhitespace);
            this.RemoveCommentsCommand = new DelegateCommand(this.RemoveComments);
            this.AddCommentsCommand = new DelegateCommand(this.AddComments);
        }

        #endregion

        #region Properties

        public Workspace Workspace { get; }

        #region Commands

        public ICommand NewFileCommand { get; }

        public ICommand OpenFileCommand { get; }

        public ICommand PromptAndOpenFileCommand { get; }

        public ICommand SaveFileCommand { get; }

        public ICommand RemoveWhitespaceCommand { get; }

        public ICommand AddWhitespaceCommand { get; }

        public ICommand RemoveCommentsCommand { get; }

        public ICommand AddCommentsCommand { get; }

        #endregion

        #endregion

        #region Methods

        public void NewFileImplementation()
        {
            this.Workspace.Query = string.Empty;
        }

        public void PromptAndOpenFileImplementation()
        {
            OpenFileDialog dialog = new();

            if (dialog.ShowDialog() == true)
            {
                this.OpenFileImplementation(dialog.FileName);
            }
        }

        public void OpenFileImplementation(object state)
        {
            if (state is null || state is not string filePath)
            {
                Debug.WriteLine($"TechDebtCommands.OpenFileImplementation(object state) state is '{(state is null ? "null" : state.GetType().Name)}'");
                return;
            }

            try
            {
                if (!File.Exists(filePath))
                {
                    this.Workspace.Status = new StatusMessage(OperationStatus.Failure, "File does not exist");
                    return;
                }

                string content = File.ReadAllText(filePath);
                this.Workspace.Query = content;
            }
            catch (Exception ex)
            {
                this.Workspace.Status = new StatusMessage(OperationStatus.Failure, "Could not load file", ex.Message);
            }
        }

        public void SaveFileImplementation()
        {
        }

        public void RemoveWhitespace()
        {
            WhitespaceMutilator mutilator = new();
            this.Workspace.Query = mutilator.Compress(this.Workspace.Query);
        }

        public void AddWhitespace()
        {
            WhitespaceMutilator mutilator = new();
            this.Workspace.Query = mutilator.Expand(this.Workspace.Query);
        }

        public void RemoveComments()
        {
            CommentMutilator mutilator = new(ScriptingLanguage.TSQL);
            this.Workspace.Query = mutilator.RemoveComments(this.Workspace.Query);
        }

        public void AddComments()
        {
            CommentMutilator mutilator = new(ScriptingLanguage.TSQL);
            this.Workspace.Query = mutilator.AddComments(this.Workspace.Query);
        }

        #endregion
    }
}
