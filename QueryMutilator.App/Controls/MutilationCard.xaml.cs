using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace QueryMutilator.App.Controls
{
    /// <summary>
    /// A card control for query mutilations, giving the user info,
    /// configs, and an execute button.
    /// </summary>
    public partial class MutilationCard : UserControl
    {
        private static readonly Duration ExpansionDuration = new(TimeSpan.FromMilliseconds(200));
        
        #region Dependency Property Registrations

        public static readonly DependencyProperty IsExpandedProperty =
            DependencyProperty.Register(
                nameof(MutilationCard.IsExpanded),
                typeof(bool),
                typeof(MutilationCard),
                new FrameworkPropertyMetadata(
                    false,
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                    OnIsExpandedChanged));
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

        public static readonly DependencyProperty HeaderBackgroundProperty =
            DependencyProperty.Register(
                nameof(MutilationCard.HeaderBackground),
                typeof(Brush),
                typeof(MutilationCard),
                new FrameworkPropertyMetadata(
                    Brushes.Gray));

        public static readonly DependencyProperty ContentBackgroundProperty =
            DependencyProperty.Register(
                nameof(MutilationCard.ContentBackground),
                typeof(Brush),
                typeof(MutilationCard),
                new FrameworkPropertyMetadata(
                    Brushes.LightGray));

        #endregion

        #region Constructor

        /// <summary>
        /// Creates an instance of <see cref="MutilationCard"/>.
        /// </summary>
        public MutilationCard()
        {
            this.InitializeComponent();
            this.Loaded += this.MutilationCard_Loaded;
        }

        #endregion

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

        /// <summary>
        /// Gets or sets a value brush to use to draw the control
        /// header.
        /// </summary>
        public Brush HeaderBackground
        {
            get => (Brush)this.GetValue(HeaderBackgroundProperty);
            set => this.SetValue(HeaderBackgroundProperty, value);
        }

        /// <summary>
        /// Gets or sets a value brush to use to draw the control
        /// header.
        /// </summary>
        public Brush ContentBackground
        {
            get => (Brush)this.GetValue(ContentBackgroundProperty);
            set => this.SetValue(ContentBackgroundProperty, value);
        }

        #endregion

        public void UpdateExpansion(bool desiredState)
        {
            if (!this.IsLoaded)
            {
                return;
            }

            // Stop any existing height animation and retain its
            // currently displayed height.
            double currentHeight = this.ExpandableContent.ActualHeight;

            this.ExpandableContent.BeginAnimation(FrameworkElement.HeightProperty, null);

            this.ExpandableContent.Height = currentHeight;

            if (!this.AnimateContent)
            {
                this.ExpandableContent.Visibility = desiredState ? Visibility.Visible : Visibility.Collapsed;

                this.ExpandableContent.Height = desiredState ? double.NaN : 0;

                return;
            }

            if (desiredState)
            {
                this.ExpandableContent.Visibility = Visibility.Visible;

                // Measure the content at its natural height.
                this.ExpandableContent.Measure(new Size(this.ExpandableContent.ActualWidth, double.PositiveInfinity));

                double targetHeight = this.ExpandableContent.DesiredSize.Height;

                this.AnimateExpansion(currentHeight, targetHeight, true);
            }
            else
            {
                this.AnimateExpansion(currentHeight, 0, false);
            }
        }

        private void AnimateExpansion(double fromHeight, double toHeight, bool expanding)
        {
            DoubleAnimation animation = new()
            {
                From = fromHeight,
                To = toHeight,
                Duration = ExpansionDuration,
                EasingFunction = new CubicEase
                {
                    EasingMode = EasingMode.EaseInOut
                },
                FillBehavior = FillBehavior.Stop
            };

            animation.Completed += (sender, e) =>
            {
                // Ignore completion if the expansion state has changed.
                if (this.IsExpanded != expanding)
                {
                    return;
                }

                this.ExpandableContent.Height =
                    expanding ? double.NaN : 0;

                if (!expanding)
                {
                    this.ExpandableContent.Visibility = Visibility.Collapsed;
                }
            };

            this.ExpandableContent.BeginAnimation(
                FrameworkElement.HeightProperty,
                animation);
        }

        private static void OnIsExpandedChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
        {
            if (dependencyObject is MutilationCard card)
            {
                card.UpdateExpansion((bool)e.NewValue);
            }
        }


        private void MutilationCard_Loaded(object sender, RoutedEventArgs e)
        {
            this.ExpandableContent.BeginAnimation(
                FrameworkElement.HeightProperty,
                null);

            this.ExpandableContent.Visibility =
                this.IsExpanded ? Visibility.Visible : Visibility.Collapsed;

            this.ExpandableContent.Height =
                this.IsExpanded ? double.NaN : 0;
        }
    }
}
