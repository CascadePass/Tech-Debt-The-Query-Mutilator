using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Input;

namespace QueryMutilator.App.Infrastructure
{
    public class DelegateCommand : ICommand
    {
        private readonly Action<object> _execute;
        private readonly Func<object, bool> _canExecute;
        private readonly Action _executeNoParam;

        public DelegateCommand(Action<object> execute, Func<object, bool> canExecute = null)
        {
            this._execute = execute ?? throw new ArgumentNullException(nameof(execute));
            this._canExecute = canExecute;
        }

        public DelegateCommand(Action execute, Func<bool> canExecute = null)
        {
            this._executeNoParam = execute ?? throw new ArgumentNullException(nameof(execute));
            this._canExecute = canExecute == null ? (Func<object, bool>)null : new Func<object, bool>(_ => canExecute());
        }

        public bool CanExecute(object parameter)
        {
            return this._canExecute == null || this._canExecute(parameter);
        }

        public void Execute(object parameter)
        {
            if (this._execute != null)
            {
                this._execute(parameter);
            }
            else
            {
                this._executeNoParam();
            }
        }

        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }
    }

    /// <summary>
    /// Base class for objects implementing <see cref="INotifyPropertyChanged"/>.
    /// </summary>
    public abstract class Observable : INotifyPropertyChanged
    {
        /// <summary>
        /// Event raised when the value of a property changes.
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// Sets the value of a property, and raises the <see cref="PropertyChanged"/>
        /// event if the value has been updated.
        /// </summary>
        /// <typeparam name="T">The type of the property.</typeparam>
        /// <param name="field">The backing field whose value to test and possibly change.</param>
        /// <param name="value">The new value of the property.</param>
        /// <param name="propertyName">The name of the property, to raise the <see cref="PropertyChanged"/> event.</param>
        /// <returns>True if the value has changed, false if it was already the new value.</returns>
        protected bool SetPropertyValue<T>(ref T field, T value, string propertyName)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
            {
                return false;
            }

            field = value;
            this.OnPropertyChanged(propertyName);
            return true;
        }

        /// <summary>
        /// Sets the value of a property, and raises the <see cref="PropertyChanged"/>
        /// event if the value has been updated.
        /// </summary>
        /// <typeparam name="T">The type of the property.</typeparam>
        /// <param name="field">The backing field whose value to test and possibly change.</param>
        /// <param name="value">The new value of the property.</param>
        /// <param name="propertyNames">The name of the properties, to raise the <see cref="PropertyChanged"/> event for.</param>
        /// <returns>True if the value has changed, false if it was already the new value.</returns>
        protected bool SetPropertyValue<T>(ref T field, T value, IEnumerable<string> propertyNames)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
            {
                return false;
            }

            field = value;

            foreach (string propertyName in propertyNames)
            {
                this.OnPropertyChanged(propertyName);
            }

            return true;
        }

        /// <summary>
        /// Raises the <see cref="PropertyChanged"/> event.
        /// </summary>
        /// <param name="propertyName">The name of the property whose
        /// value has changed.</param>
        protected virtual void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public abstract class ViewModel : Observable, INotifyDataErrorInfo
    {
        private ConcurrentDictionary<string, ObservableCollection<object>> errors = new();

        public event EventHandler<DataErrorsChangedEventArgs> ErrorsChanged;

        /// <summary>
        /// Gets a value indicating whether there are errors in the information
        /// the ViewModel is showing.
        /// </summary>
        /// <remarks>
        /// Use <see cref="AddError(string, string)"/>, <see cref="RemoveError(string, string)"/>,
        /// <see cref="ClearErrors(string)"/>, and <see cref="ClearErrors()"/> to manage the errors
        /// for properties in the ViewModel.
        /// </remarks>
        public bool HasErrors => this.errors.Count > 0;

        /// <summary>
        /// Adds an error associated with a specific property to the error collection.
        /// </summary>
        /// <remarks>If the specified property does not already have an associated error list, a new list
        /// is created.  If the error is not already present in the list for the specified property, it is
        /// added,  and the <see cref="OnErrorsChanged"/> event is raised to notify listeners of the change.</remarks>
        /// <param name="propertyName">The name of the property for which the error is being added. Cannot be <see langword="null"/> or empty.</param>
        /// <param name="error">The error to associate with the specified property. Cannot be <see langword="null"/> or empty.</param>
        public virtual void AddError(string propertyName, object error)
        {
            if (!this.errors.TryGetValue(propertyName, out var errorList))
            {
                errorList = [];
                this.errors[propertyName] = errorList;
            }
            if (!errorList.Contains(error))
            {
                errorList.Add(error);
                this.OnErrorsChanged(this, new DataErrorsChangedEventArgs(propertyName));
            }
        }

        /// <summary>
        /// Removes an error associated with a specific property from the error collection.
        /// </summary>
        /// <param name="propertyName">The name of the property for which the error is being added. Cannot be <see langword="null"/> or empty.</param>
        /// <param name="error">The error message to associate with the specified property. Cannot be <see langword="null"/> or empty.</param>
        public virtual void RemoveError(string propertyName, object error)
        {
            if (this.errors.TryGetValue(propertyName, out var errorList))
            {
                if (errorList.Contains(error))
                {
                    errorList.Remove(error);
                    this.OnErrorsChanged(this, new DataErrorsChangedEventArgs(propertyName));
                }
            }
        }

        /// <summary>
        /// Clears all validation errors from the current instance.
        /// </summary>
        /// <remarks>This method removes all errors and raises the <see cref="OnErrorsChanged"/> event    
        /// to notify listeners that the error state has changed.</remarks>
        public virtual void ClearErrors()
        {
            this.errors.Clear();
            this.OnErrorsChanged(this, new DataErrorsChangedEventArgs(null));
        }

        /// <summary>
        /// Clears all validation errors for the specified property or all properties if no property name is provided.
        /// </summary>
        /// <remarks>This method raises the <see cref="ErrorsChanged"/> event to notify listeners that the
        /// validation errors have been updated.</remarks>
        /// <param name="propertyName">The name of the property for which to clear validation errors. If <see langword="null"/> or empty, clears
        /// errors for all properties.</param>
        public virtual void ClearErrors(string propertyName)
        {
            if (string.IsNullOrEmpty(propertyName))
            {
                this.errors.Clear();
                this.OnErrorsChanged(this, new DataErrorsChangedEventArgs(null));
            }
            else if (this.errors.TryRemove(propertyName, out var errorList))
            {
                errorList.Clear();
                this.OnErrorsChanged(this, new DataErrorsChangedEventArgs(propertyName));
            }
        }

        /// <summary>
        /// Retrieves the validation errors associated with a specified property or all properties.
        /// </summary>
        /// <remarks>This method is typically used to retrieve validation errors for data binding or user
        /// input validation scenarios.</remarks>
        /// <param name="propertyName">The name of the property for which to retrieve validation errors.  If <see langword="null"/> or an empty
        /// string, errors for all properties are returned.</param>
        /// <returns>An <see cref="IEnumerable"/> containing the validation errors for the specified property,  or all validation
        /// errors if <paramref name="propertyName"/> is <see langword="null"/> or empty.  Returns <see
        /// langword="null"/> if no errors exist for the specified property.</returns>
        public virtual IEnumerable GetErrors(string propertyName)
        {
            if (string.IsNullOrEmpty(propertyName))
            {
                return this.errors.Values.SelectMany(e => e).ToList();
            }

            if (this.errors.TryGetValue(propertyName, out var errorList))
            {
                return errorList;
            }

            return null;
        }


        protected void OnErrorsChanged(object sender, DataErrorsChangedEventArgs args)
        {
            this.ErrorsChanged?.Invoke(this, args);
            this.OnPropertyChanged(nameof(this.HasErrors));
        }
    }

    public enum KnownFont
    {
        SegoeMdl2Assets,

        SegoeFluentAssets,

        WingDings,

        WebDings,
    }

    public class Glyph
    {
        #region Constructors

        public Glyph() { }

        public Glyph(string content)
        {
            this.Character = content;
            this.FontFamily = Glyph.DefaultFontFamily;
        }

        public Glyph(string content, string fontFamily)
        {
            this.Character = content;
            this.FontFamily = fontFamily;
        }

        public Glyph(string content, KnownFont fontFamily)
        {
            this.Character = content;
            this.FontFamily = fontFamily switch
            {
                KnownFont.SegoeMdl2Assets => "Segoe MDL2 Assets",
                KnownFont.SegoeFluentAssets => throw new System.NotImplementedException(),
                KnownFont.WingDings => throw new System.NotImplementedException(),
                KnownFont.WebDings => throw new System.NotImplementedException(),
                _ => throw new System.NotImplementedException(),
            };
        }

        static Glyph()
        {
            Glyph.DefaultFontFamily = "Segoe MDL2 Assets";
        }

        #endregion

        public string Character { get; }

        public string FontFamily { get; }

        public static string DefaultFontFamily { get; set; }
    }
}
