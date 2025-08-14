//-----------------------------------------------------------------------
// <copyright file="FunctionConfiguration.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the FunctionConfiguration class which represents the configuration of a function.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.Model.Functions
{
    using System;
    using System.Windows.Media;
    using Hausuebung3.Helper;

    /// <summary>
    /// Defines the <see cref="FunctionConfiguration" /> which represents the configuration of a function.
    /// </summary>
    public class FunctionConfiguration : NotifyPropertyChanged
    {
        /// <summary>
        /// Defines the function.
        /// </summary>
        private PlotFunction function;

        /// <summary>
        /// Defines the color.
        /// </summary>
        private SolidColorBrush color = new SolidColorBrush(Colors.Black);

        /// <summary>
        /// Defines the line width.
        /// </summary>
        private double lineWidth = 1;

        /// <summary>
        /// Defines the visibility.
        /// </summary>
        private bool visibility = true;

        /// <summary>
        /// Initializes a new instance of the <see cref="FunctionConfiguration"/> class.
        /// </summary>
        /// <param name="function">The function.</param>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the function is null.
        /// </exception>
        public FunctionConfiguration(PlotFunction function)
        {
            this.Function = function;
            this.function.OnUpdate += this.OnFunctionUpdateHandler;
        }

        /// <summary>
        /// Gets the function.
        /// </summary>
        /// <value>The function.</value>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the function is null.
        /// </exception>
        public PlotFunction Function
        {
            get
            {
                return this.function;
            }

            private set
            {
                Validator.NotNull(value, nameof(this.Function));
                this.function = value;
                this.FireOnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets the color of the function.
        /// </summary>
        /// <value>The color of the function.</value>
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
        /// Gets or sets a value indicating whether the function is visible.
        /// </summary>
        /// <value>Whether the function is visible.</value>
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

        /// <summary>
        /// Handles changes of the function.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The event arguments.</param>
        private void OnFunctionUpdateHandler(object sender, EventArgs e)
        {
            this.FireOnPropertyChanged(nameof(this.Function));
        }
    }
}
