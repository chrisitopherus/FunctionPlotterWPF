//-----------------------------------------------------------------------
// <copyright file="SettingsVM.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the SettingsVM class which represents view model of the settings.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.ViewModel
{
    using System;
    using System.Windows;
    using Hausuebung3.Helper;
    using Hausuebung3.ViewModel.Plot;

    /// <summary>
    /// Defines the <see cref="SettingsVM" /> which represents view model of the settings.
    /// </summary>
    public class SettingsVM : ViewModelBase
    {
        /// <summary>
        /// Defines the visibility dependency property.
        /// </summary>
        public static readonly DependencyProperty VisibilityProperty
            = DependencyProperty.Register("Visibility", typeof(Visibility), typeof(SettingsVM));

        /// <summary>
        /// Defines the plot view model.
        /// </summary>
        private PlotVM plotVM;

        /// <summary>
        /// Initializes a new instance of the <see cref="SettingsVM"/> class.
        /// </summary>
        /// <param name="plotVM">The plot view model.</param>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the plot view model is null.
        /// </exception>
        public SettingsVM(PlotVM plotVM)
        {
            this.PlotVM = plotVM;
            this.Visibility = Visibility.Collapsed;
        }

        /// <summary>
        /// Gets or sets the visibility.
        /// </summary>
        /// <value>The visibility.</value>
        public Visibility Visibility
        {
            get
            {
                return (Visibility)this.GetValue(VisibilityProperty);
            }

            set
            {
                this.SetValue(VisibilityProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the plot view model.
        /// </summary>
        /// <value>The plot view model.</value>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the plot view model is null.
        /// </exception>
        public PlotVM PlotVM
        {
            get
            {
                return this.plotVM;
            }

            set
            {
                Validator.NotNull(value, nameof(this.PlotVM));
                this.plotVM = value;
            }
        }
    }
}
