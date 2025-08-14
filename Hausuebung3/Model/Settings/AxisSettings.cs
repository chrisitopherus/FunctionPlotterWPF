//-----------------------------------------------------------------------
// <copyright file="AxisSettings.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the AxisSettings class which represents the settings of an axis.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.Model.Settings
{
    using System;
    using System.Windows.Media;
    using Hausuebung3.Helper;

    /// <summary>
    /// Defines the <see cref="AxisSettings" /> which represents the settings of an axis.
    /// </summary>
    public class AxisSettings : NotifyPropertyChanged
    {
        /// <summary>
        /// Defines the color of the axis.
        /// </summary>
        private SolidColorBrush color = new SolidColorBrush(Colors.Black);

        /// <summary>
        /// Defines the settings of the grid for the axis.
        /// </summary>
        private GridSettings gridSettings = new GridSettings();

        /// <summary>
        /// Defines the minimum value of the axis.
        /// </summary>
        private double lowerLimit = -3;

        /// <summary>
        /// Defines the maximum value of the axis.
        /// </summary>
        private double upperLimit = 3;

        /// <summary>
        /// Initializes a new instance of the <see cref="AxisSettings"/> class.
        /// </summary>
        public AxisSettings()
        {
            this.Visibility = true;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AxisSettings"/> class.
        /// </summary>
        /// <param name="color">The color of the axis.</param>
        /// <param name="lowerLimit">The minimum value of the axis.</param>
        /// <param name="upperLimit">The maximum value of the axis.</param>
        /// <param name="visibility">The visibility of the axis.</param>
        /// <param name="grid">The settings of the grid.</param>
        /// <exception cref="ArgumentNullException">
        /// Is raised if...
        /// ...the color is null or
        /// ...the grid is null.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Is raised if the lower limit is greater or equal the upper limit.
        /// </exception>
        public AxisSettings(SolidColorBrush color, double lowerLimit, double upperLimit, bool visibility, GridSettings grid)
        {
            if (lowerLimit > upperLimit)
            {
                throw new ArgumentOutOfRangeException(nameof(lowerLimit));
            }

            this.Color = color;
            this.UpperLimit = upperLimit;
            this.LowerLimit = lowerLimit;
            this.Visibility = visibility;
            this.Grid = grid;
        }

        /// <summary>
        /// Gets or sets the minimum value of the axis.
        /// </summary>
        /// <value>The minimum value of the axis.</value>
        public double LowerLimit
        {
            get
            {
                return this.lowerLimit;
            }

            set
            {
                if (value < this.UpperLimit)
                {
                    this.lowerLimit = value;
                }

                this.FireOnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets the maximum value of the axis.
        /// </summary>
        /// <value>The maximum value of the axis.</value>
        public double UpperLimit
        {
            get
            {
                return this.upperLimit;
            }

            set
            {
                if (value > this.LowerLimit)
                {
                    this.upperLimit = value;
                }

                this.FireOnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets the color of the axis.
        /// </summary>
        /// <value>The color of the axis.</value>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the color is null.
        /// </exception>
        public SolidColorBrush Color
        {
            get
            {
                return this.color;
            }

            set
            {
                Validator.NotNull(value, nameof(this.Color));
                this.color = value;
                this.FireOnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the axis is visible.
        /// </summary>
        /// <value>Whether the axis is visible.</value>
        public bool Visibility { get; set; }

        /// <summary>
        /// Gets or sets the settings of the grid.
        /// </summary>
        /// <value>The setting of the grid.</value>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the settings are null.
        /// </exception>
        public GridSettings Grid
        {
            get
            {
                return this.gridSettings;
            }

            set
            {
                Validator.NotNull(value, nameof(this.Grid));
                this.gridSettings = value;
                this.FireOnPropertyChanged();
            }
        }
    }
}
