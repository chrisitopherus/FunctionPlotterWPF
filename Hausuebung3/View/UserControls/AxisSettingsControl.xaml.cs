//-----------------------------------------------------------------------
// <copyright file="AxisSettingsControl.xaml.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the AxisSettingsControl class which represents the interactionlogic for the axis settings control.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.View.UserControls
{
    using System.Windows;
    using System.Windows.Controls;

    /// <summary>
    /// Defines the <see cref="AxisSettingsControl"/> which represents the interaction logic for the axis settings control.
    /// </summary>
    public partial class AxisSettingsControl : UserControl
    {
        /// <summary>
        /// Defines the is range readonly dependency property.
        /// </summary>
        public static readonly DependencyProperty IsRangeReadOnlyProperty
            = DependencyProperty.Register("IsRangeReadOnly", typeof(bool), typeof(AxisSettingsControl));

        /// <summary>
        /// Initializes a new instance of the <see cref="AxisSettingsControl"/> class.
        /// </summary>
        public AxisSettingsControl()
        {
            this.InitializeComponent();
        }

        /// <summary>
        /// Gets or sets a value indicating whether the range is readonly.
        /// </summary>
        /// <value>Whether the range is readonly.</value>
        public bool IsRangeReadOnly
        {
            get
            {
                return (bool)this.GetValue(IsRangeReadOnlyProperty);
            }

            set
            {
                this.SetValue(IsRangeReadOnlyProperty, value);
            }
        }
    }
}
