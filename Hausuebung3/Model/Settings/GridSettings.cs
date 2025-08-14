//-----------------------------------------------------------------------
// <copyright file="GridSettings.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the GridSettings class which represents the settings of a grid.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.Model.Settings
{
    using System;
    using System.Windows.Media;
    using Hausuebung3.Helper;

    /// <summary>
    /// Defines the <see cref="GridSettings" /> which represents the settings of a grid.
    /// </summary>
    public class GridSettings : NotifyPropertyChanged
    {
        /// <summary>
        /// Defines the interval of the gridlines.
        /// </summary>
        private double interval = 1;

        /// <summary>
        /// Defines the line width of the gridlines.
        /// </summary>
        private double lineWidth = 0.1;

        /// <summary>
        /// Defines the color of the gridlines.
        /// </summary>
        private SolidColorBrush color = new SolidColorBrush(Colors.Black);

        /// <summary>
        /// Defines the visibility of the gridlines.
        /// </summary>
        private bool visibility = true;

        /// <summary>
        /// Initializes a new instance of the <see cref="GridSettings"/> class.
        /// </summary>
        public GridSettings()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GridSettings"/> class.
        /// </summary>
        /// <param name="color">The color of the gridlines.</param>
        /// <param name="interval">The interval of the gridlines.</param>
        /// <param name="lineWidth">The line width of the gridlines.</param>
        /// <param name="visibility">The visibility of the gridlines.</param>
        public GridSettings(SolidColorBrush color, double interval, double lineWidth, bool visibility)
        {
            this.Color = color;
            this.interval = interval;
            this.lineWidth = lineWidth;
            this.Visibility = visibility;
        }

        /// <summary>
        /// Gets or sets the interval.
        /// </summary>
        /// <value>The interval.</value>
        public double Interval
        {
            get
            {
                return this.interval;
            }

            set
            {
                if (value > 0)
                {
                    this.interval = value;
                }

                this.FireOnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets the line width.
        /// </summary>
        /// <value>The line width.</value>
        public double LineWidth
        {
            get
            {
                return this.lineWidth;
            }

            set
            {
                if (value > 0)
                {
                    this.lineWidth = value;
                }

                this.FireOnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets the color.
        /// </summary>
        /// <value>The color.</value>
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
        /// Gets or sets a value indicating whether its visible.
        /// </summary>
        /// <value>Whether its visible.</value>
        public bool Visibility
        {
            get
            {
                return this.visibility;
            }

            set
            {
                this.visibility = value;
                this.FireOnPropertyChanged();
            }
        }
    }
}
