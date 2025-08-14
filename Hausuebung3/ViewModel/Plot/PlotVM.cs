//-----------------------------------------------------------------------
// <copyright file="PlotVM.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the PlotVM class which represents the view model of the plot.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.ViewModel.Plot
{
    using System;
    using System.Collections.Generic;
    using System.Windows;
    using Hausuebung3.Helper;
    using Hausuebung3.Model.Functions;
    using Hausuebung3.Model.Settings;

    /// <summary>
    /// Defines the <see cref="PlotVM" /> which represents the view model of the plot.
    /// </summary>
    public class PlotVM : ViewModelBase
    {
        /// <summary>
        /// Defines the settings dependency property.
        /// </summary>
        public static readonly DependencyProperty SettingsProperty
            = DependencyProperty.Register("Settings", typeof(PlotSettings), typeof(PlotVM));

        /// <summary>
        /// Initializes a new instance of the <see cref="PlotVM"/> class.
        /// </summary>
        public PlotVM()
        {
            this.Settings = new PlotSettings();
        }

        /// <summary>
        /// Gets or sets the settings.
        /// </summary>
        /// <value>The settings.</value>
        public PlotSettings Settings
        {
            get
            {
                return (PlotSettings)this.GetValue(SettingsProperty);
            }

            set
            {
                this.SetValue(SettingsProperty, value);
            }
        }

        /// <summary>
        /// Imports a settings state.
        /// </summary>
        /// <param name="settings">The settings.</param>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the settings are null.
        /// </exception>
        public void ImportState(PlotSettings settings)
        {
            Validator.NotNull(settings, nameof(settings));
            this.Settings.XAxis = settings.XAxis;
            this.Settings.YAxis = settings.YAxis;
            this.ReplaceFunctions(settings.FunctionConfigs);
        }

        /// <summary>
        /// Replaces the current functions with new ones.
        /// </summary>
        /// <param name="configs">The function configurations set.</param>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the functions are null.
        /// </exception>
        public void ReplaceFunctions(IEnumerable<FunctionConfiguration> configs)
        {
            Validator.NotNull(configs, nameof(configs));
            this.Settings.FunctionConfigs.Clear();
            foreach (var config in configs)
            {
                this.Settings.FunctionConfigs.Add(config);
            }
        }
    }
}
