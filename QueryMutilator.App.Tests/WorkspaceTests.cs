using System;
using System.Collections.Generic;
using System.Text;

namespace QueryMutilator.App.Tests
{
    /// <summary>
    /// Verifies the basic public API contracts of the Workspace ViewModel.
    /// </summary>
    /// <remarks>
    /// These tests deliberately verify simple operations, including property
    /// backing-field correctness. WPF ViewModels are susceptible to copy/paste
    /// mistakes where getters and setters reference different fields.
    /// 
    /// Keeping these tests separate from behavioral tests provides more
    /// specific diagnostic information when a regression occurs.
    /// </remarks>
    [TestClass]
    public class WorkspaceApiTests
    {
        /// <summary>
        /// This test verifies the MainWindow VM can be created with no
        /// global state being necessary.
        /// </summary>
        [TestMethod]
        public void Workspace_CanBeCreatedWithoutApplicationInitialization()
        {
            Workspace instance = new();
        }

        #region Query

        /// <summary>
        /// WPF encourages properties with backing fields, this test is
        /// here to catch typos where a property operates on the wrong
        /// member field.
        /// </summary>
        [TestMethod]
        public void Query_BackedCorrectly()
        {
            string value = "123456789";
            Workspace instance = new();

            // The test needs to assign a value that the property doesn't
            // already have.
            Assert.AreNotEqual(value, instance.Query);

            instance.Query = value;
            Assert.AreEqual(value, instance.Query);
        }

        [TestMethod]
        public void Query_WhenChanged_RaisesPropertyChanged()
        {
            Workspace instance = new();

            string changedProperty = null;

            instance.PropertyChanged += (sender, args) =>
            {
                changedProperty = args.PropertyName;
            };

            instance.Query = "SELECT 1";

            Assert.AreEqual(nameof(Workspace.Query), changedProperty);
        }

        #endregion

        #region IsBusy

        /// <summary>
        /// WPF encourages properties with backing fields, this test is
        /// here to catch typos where a property operates on the wrong
        /// member field.
        /// </summary>
        [TestMethod]
        public void IsBusy_BackedCorrectly()
        {
            Workspace instance = new();

            instance.IsBusy = true;
            Assert.IsTrue(instance.IsBusy);

            instance.IsBusy = false;
            Assert.IsFalse(instance.IsBusy);
        }

        [TestMethod]
        public void IsBusy_WhenChanged_RaisesPropertyChanged()
        {
            Workspace instance = new();

            string changedProperty = null;

            instance.PropertyChanged += (sender, args) =>
            {
                changedProperty = args.PropertyName;
            };

            instance.IsBusy = !instance.IsBusy;

            Assert.AreEqual(nameof(Workspace.IsBusy), changedProperty);
        }

        #endregion

        #region Commands (exist)

        [TestMethod]
        public void RemoveWhitespaceCommand_IsNotNull()
        {
            Workspace instance = new();
            Assert.IsNotNull(instance.RemoveWhitespaceCommand);
        }

        [TestMethod]
        public void AddWhitespaceCommand_IsNotNull()
        {
            Workspace instance = new();
            Assert.IsNotNull(instance.AddWhitespaceCommand);
        }

        [TestMethod]
        public void RemoveCommentsCommand_IsNotNull()
        {
            Workspace instance = new();
            Assert.IsNotNull(instance.RemoveCommentsCommand);
        }

        #endregion
    }

    [TestClass]
    public class WorkspaceTests
    {
        // More complicated and important tests go here, like the commands do the expected thing.
    }
}
