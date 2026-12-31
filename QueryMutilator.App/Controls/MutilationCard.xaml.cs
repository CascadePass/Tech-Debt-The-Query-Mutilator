using System.Windows;
using System.Windows.Controls;

namespace QueryMutilator.App.Controls
{
    /// <summary>
    /// A card control for query mutilations, giving the user info,
    /// configs, and an execute button.
    /// </summary>
    public partial class MutilationCard : UserControl
    {
        #region Dependency Property Registrations

        public static readonly DependencyProperty IsExpandedProperty =
            DependencyProperty.Register(
                nameof(MutilationCard.IsExpanded),
                typeof(bool),
                typeof(MutilationCard),
                new FrameworkPropertyMetadata(
                    false,
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));
        public static readonly DependencyProperty AnimateContentProperty =
            DependencyProperty.Register(
                nameof(MutilationCard.AnimateContent),
                typeof(bool),
                typeof(MutilationCard),
                new FrameworkPropertyMetadata(
                    true));

        public static readonly DependencyProperty AnimateGlyphProperty =
            DependencyProperty.Register(
                nameof(MutilationCard.AnimateGlyph),
                typeof(bool),
                typeof(MutilationCard),
                new FrameworkPropertyMetadata(
                    true));

        #endregion

        /// <summary>
        /// Creates an instance of <see cref="MutilationCard"/>.
        /// </summary>
        public MutilationCard()
        {
            InitializeComponent();
        }

        #region Properties

        /// <summary>
        /// Gets or sets a value indicating whether the control is
        /// in an expanded state (with content visible).
        /// </summary>
        public bool IsExpanded
        {
            get => (bool)this.GetValue(IsExpandedProperty);
            set => this.SetValue(IsExpandedProperty, value);
        }

        /// <summary>
        /// Gets or sets a value indicating whether the control
        /// animates state transitions between expanded or open and
        /// collapsed or closed.
        /// </summary>
        public bool AnimateContent
        {
            get => (bool)this.GetValue(AnimateContentProperty);
            set => this.SetValue(AnimateContentProperty, value);
        }

        /// <summary>
        /// Gets or sets a value indicating whether the control
        /// animates its chevron during state transitions between
        /// expanded or open and collapsed or closed.
        /// </summary>
        public bool AnimateGlyph
        {
            get => (bool)this.GetValue(AnimateGlyphProperty);
            set => this.SetValue(AnimateGlyphProperty, value);
        }

        #endregion
    }
}
