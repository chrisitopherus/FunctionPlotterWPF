//-----------------------------------------------------------------------
// <copyright file="CustomColorPicker.xaml.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the CustomColorPicker class which represents the interactionlogic for the color picker control.
// </summary>
//-----------------------------------------------------------------------

namespace UtilityControls.ColorPicker
{
    using System;
    using System.Windows;
    using System.Windows.Controls;
    using System.Windows.Media;

    /// <summary>
    /// Defines the <see cref="AxisSettingsControl"/> which represents the interaction logic for the color picker control.
    /// </summary>
    public partial class CustomColorPicker : UserControl
    {
        /// <summary>
        /// Defines the selected color dependency property.
        /// </summary>
        public static readonly DependencyProperty SelectedColorProperty
            = DependencyProperty.Register(
                "SelectedColor",
                typeof(SolidColorBrush),
                typeof(CustomColorPicker),
                new PropertyMetadata(OnSelectedColorChanged));

        /// <summary>
        /// Defines the change button color dependency property.
        /// </summary>
        public static readonly DependencyProperty ChangeButtonColorProperty
            = DependencyProperty.Register(
                "ChangeButtonColor",
                typeof(SolidColorBrush),
                typeof(CustomColorPicker));

        /// <summary>
        /// Defines the view model.
        /// </summary>
        private CustomColorPickerVM vm;

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomColorPicker"/> class.
        /// </summary>
        public CustomColorPicker()
        {
            this.InitializeComponent();
            this.vm = new CustomColorPickerVM();
        }

        /// <summary>
        /// Gets or sets the change button color.
        /// </summary>
        /// <value>The change button color.</value>
        public SolidColorBrush ChangeButtonColor
        {
            get
            {
                return (SolidColorBrush)this.GetValue(ChangeButtonColorProperty);
            }

            set
            {
                this.SetValue(ChangeButtonColorProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the selected color.
        /// </summary>
        /// <value>The selected color.</value>
        public SolidColorBrush SelectedColor
        {
            get
            {
                return (SolidColorBrush)this.GetValue(SelectedColorProperty);
            }

            set
            {
                this.SetValue(SelectedColorProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the view model.
        /// </summary>
        /// <value>The view model.</value>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the view model is null.
        /// </exception>
        public CustomColorPickerVM ViewModel
        {
            get
            {
                return this.vm;
            }

            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException(nameof(this.ViewModel), "The specified value must not be null.");
                }

                this.vm = value;
            }
        }

        /// <summary>
        /// Handles selected color changes.
        /// </summary>
        /// <param name="d">The dependency properties.</param>
        /// <param name="e">The event arguments.</param>
        private static void OnSelectedColorChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var colorPicker = (CustomColorPicker)d;
            colorPicker.vm.UpdatePreview(colorPicker.SelectedColor);
        }

        /// <summary>
        /// Handles the color changes.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The event arguments.</param>
        private void ChangeColorHandler(object sender, RoutedEventArgs e)
        {
            this.SelectedColor = new SolidColorBrush(Color.FromRgb(this.vm.R, this.vm.G, this.vm.B));
        }
    }
}
