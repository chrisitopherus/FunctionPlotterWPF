//-----------------------------------------------------------------------
// <copyright file="PlotSettings.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the PlotSettings class which represents the settings of a plot.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.Model.Settings
{
    using System;
    using System.Collections.Generic;
    using Hausuebung3.Helper;
    using Hausuebung3.Model.Functions;

    /// <summary>
    /// Defines the <see cref="PlotSettings" /> which represents the settings of a plot.
    /// </summary>
    public class PlotSettings : NotifyPropertyChanged
    {
        /// <summary>
        /// Defines the settings of the x axis.
        /// </summary>
        private AxisSettings xAxis;

        /// <summary>
        /// Defines the settings of the y axis.
        /// </summary>
        private AxisSettings yAxis;

        /// <summary>
        /// Defines the zoom.
        /// </summary>
        private ZoomSettings zoom;

        /// <summary>
        /// Defines the function configurations.
        /// </summary>
        private ObservablePropertyCollection<FunctionConfiguration> functionConfigurations;

        /// <summary>
        /// Initializes a new instance of the <see cref="PlotSettings"/> class.
        /// </summary>
        public PlotSettings()
        {
            this.FunctionConfigs = new ObservablePropertyCollection<FunctionConfiguration>();
            this.XAxis = new AxisSettings();
            this.YAxis = new AxisSettings();
            this.Zoom = new ZoomSettings();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PlotSettings"/> class.
        /// </summary>
        /// <param name="xAxis">The settings of the x axis.</param>
        /// <param name="yAxis">The settings of the y axis.</param>
        /// <param name="functions">The function configurations.</param>
        /// <exception cref="ArgumentNullException">
        /// Is raised if...
        /// ...the x axis is null or
        /// ...the y axis is null or
        /// ...the functions are null.
        /// </exception>
        public PlotSettings(AxisSettings xAxis, AxisSettings yAxis, IEnumerable<FunctionConfiguration> functions)
        {
            this.FunctionConfigs = new ObservablePropertyCollection<FunctionConfiguration>();
            foreach (var function in functions)
            {
                this.FunctionConfigs.Add(function);
            }

            this.XAxis = xAxis;
            this.YAxis = yAxis;
        }

        /// <summary>
        /// Gets or sets the function configurations.
        /// </summary>
        /// <value>The function configurations.</value>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the function configurations are null.
        /// </exception>
        public ObservablePropertyCollection<FunctionConfiguration> FunctionConfigs
        {
            get
            {
                return this.functionConfigurations;
            }

            set
            {
                Validator.NotNull(value, nameof(this.FunctionConfigs));
                this.functionConfigurations = value;
                this.FireOnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets the settings of the x axis.
        /// </summary>
        /// <value>The settings of the x axis.</value>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the settings of the x axis are null.
        /// </exception>
        public AxisSettings XAxis
        {
            get
            {
                return this.xAxis;
            }

            set
            {
                Validator.NotNull(value, nameof(this.XAxis));
                this.xAxis = value;
                this.FireOnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets the settings of the y axis.
        /// </summary>
        /// <value>The settings of the y axis.</value>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the settings of the y axis are null.
        /// </exception>
        public AxisSettings YAxis
        {
            get
            {
                return this.yAxis;
            }

            set
            {
                Validator.NotNull(value, nameof(this.YAxis));
                this.yAxis = value;
                this.FireOnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets the zoom settings.
        /// </summary>
        /// <value>The zoom settings.</value>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the settings are null.
        /// </exception>
        public ZoomSettings Zoom
        {
            get
            {
                return this.zoom;
            }

            set
            {
                Validator.NotNull(value, nameof(this.Zoom));
                this.zoom = value;
                this.FireOnPropertyChanged();
            }
        }
    }
}
