//-----------------------------------------------------------------------
// <copyright file="GridLineInformation.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the GridLineInformation class which represents the information about grid lines.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.Model
{
    using System;
    using Hausuebung3.Helper;

    /// <summary>
    /// Defines the <see cref="GridLineInformation" /> which represents the information about grid lines.
    /// </summary>
    public class GridLineInformation
    {
        /// <summary>
        /// Defines the scale.
        /// </summary>
        private double scale;

        /// <summary>
        /// Defines the step size.
        /// </summary>
        private double stepSize;

        /// <summary>
        /// Defines the amount of lines.
        /// </summary>
        private int count;

        /// <summary>
        /// Initializes a new instance of the <see cref="GridLineInformation"/> class.
        /// </summary>
        /// <param name="scale">The scale factor.</param>
        /// <param name="stepSize">The step size.</param>
        /// <param name="count">The amount of grid lines.</param>
        /// <param name="start">The start of the grid lines.</param>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Is raised if...
        /// ...the scale is less than 0 or
        /// ...the step size is less than 0 or
        /// ...the amount of lines is less than 0.
        /// </exception>
        public GridLineInformation(double scale, double stepSize, int count, double start)
        {
            this.Scale = scale;
            this.StepSize = stepSize;
            this.Count = count;
            this.Start = start;
        }

        /// <summary>
        /// Gets the step size.
        /// </summary>
        /// <value>The step size.</value>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Is raised if the step size is less than 0.
        /// </exception>
        public double StepSize
        {
            get
            {
                return this.stepSize;
            }

            private set
            {
                Validator.NotLower(value, 0, nameof(this.StepSize));
                this.stepSize = value;
            }
        }

        /// <summary>
        /// Gets the amount of grid lines.
        /// </summary>
        /// <value>The amount of grid lines.</value>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Is raised if the amount is less than 0.
        /// </exception>
        public int Count
        {
            get
            {
                return this.count;
            }

            private set
            {
                Validator.NotLower(value, 0, nameof(this.Count));
                this.count = value;
            }
        }

        /// <summary>
        /// Gets the scale.
        /// </summary>
        /// <value>The scale.</value>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Is raised if the scale is less than 0.
        /// </exception>
        public double Scale
        {
            get
            {
                return this.scale;
            }

            private set
            {
                Validator.NotLower(value, 0, nameof(this.Scale));
                this.scale = value;
            }
        }

        /// <summary>
        /// Gets the start of the grid lines.
        /// </summary>
        /// <value>The start of the grid lines.</value>
        public double Start { get; private set; }
    }
}
