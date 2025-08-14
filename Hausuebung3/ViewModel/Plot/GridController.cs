//-----------------------------------------------------------------------
// <copyright file="GridController.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the GridController class which represents a controller for the grid.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.ViewModel.Plot
{
    using System;
    using Hausuebung3.Helper;
    using Hausuebung3.Model;
    using Hausuebung3.Model.Settings;

    /// <summary>
    /// Defines the <see cref="GridController" /> which represents a controller for the grid.
    /// </summary>
    public class GridController
    {
        /// <summary>
        /// Defines the maximum of horizontal grid lines.
        /// </summary>
        private readonly int maxHorizontalGridLines = 35;

        /// <summary>
        /// Defines the minimum of horizontal grid lines.
        /// </summary>
        private readonly int minHorizontalGridLines = 4;

        /// <summary>
        /// Initializes a new instance of the <see cref="GridController"/> class.
        /// </summary>
        public GridController()
        {
        }

        /// <summary>
        /// Creates the information about the vertical grid lines.
        /// </summary>
        /// <param name="axis">The axis settings.</param>
        /// <param name="length">The length of the view.</param>
        /// <returns>The information about the vertical grid lines.</returns>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the axis is null.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Is raised if the length is less than 0.
        /// </exception>
        public GridLineInformation CreateVerticalGridInformation(AxisSettings axis, double length)
        {
            Validator.NotNull(axis, nameof(axis));
            Validator.NotLower(length, 0, nameof(length));
            double range = axis.UpperLimit - axis.LowerLimit;
            double scale = length / range;
            double step = axis.Grid.Interval;
            int amountOfLines = Convert.ToInt32(Math.Ceiling(range / step));
            double start = Math.Abs(axis.LowerLimit % step) * scale;
            return new GridLineInformation(scale, step, amountOfLines, start);
        }

        /// <summary>
        /// Creates the information about the horizontal grid lines.
        /// </summary>
        /// <param name="axis">The axis settings.</param>
        /// <param name="length">The length of the view.</param>
        /// <param name="isZoomActive">Whether zoom is currently active.</param>
        /// <returns>The information about the horizontal grid lines.</returns>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the axis is null.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Is raised if the length is less than 0.
        /// </exception>
        public GridLineInformation CreateHorizontalGridInformation(AxisSettings axis, double length, bool isZoomActive)
        {
            Validator.NotNull(axis, nameof(axis));
            Validator.NotLower(length, 0, nameof(length));
            double range = axis.UpperLimit != axis.LowerLimit ? axis.UpperLimit - axis.LowerLimit : Math.Abs(axis.UpperLimit);
            double scale = length / range;
            double step = axis.Grid.Interval;
            int amountOfLines = Convert.ToInt32(Math.Ceiling(range / step));

            if (!isZoomActive)
            {
                if (amountOfLines < this.minHorizontalGridLines)
                {
                    // Update the step value to fit the minimum number of grid lines
                    step = range / this.minHorizontalGridLines;
                    amountOfLines = Convert.ToInt32(Math.Ceiling(range / step));
                    axis.Grid.Interval = step;
                }
                else if (amountOfLines > this.maxHorizontalGridLines)
                {
                    // Update the step value to fit the maximum number of grid lines
                    step = range / this.maxHorizontalGridLines;
                    amountOfLines = Convert.ToInt32(Math.Ceiling(range / step));
                    axis.Grid.Interval = step;
                }
            }

            double start = Math.Abs(axis.UpperLimit % step) * scale;
            return new GridLineInformation(scale, step, amountOfLines, start);
        }
    }
}
