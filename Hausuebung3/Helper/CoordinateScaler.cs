//-----------------------------------------------------------------------
// <copyright file="CoordinateScaler.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the CoordinateScaler class which represents an utility to scale given values relative to a given value.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.Helper
{
    using System;
    using Hausuebung3.Model.Settings;

    /// <summary>
    /// Defines the <see cref="CoordinateScaler" /> which represents an utility to scale given values relative to a given value.
    /// </summary>
    public class CoordinateScaler
    {
        /// <summary>
        /// Defines the absolute range of x values.
        /// </summary>
        private double xRange;

        /// <summary>
        /// Defines the minimum x value.
        /// </summary>
        private double xMin;

        /// <summary>
        /// Defines the maximum x value.
        /// </summary>
        private double xMax;

        /// <summary>
        /// Defines the absolute range of y values.
        /// </summary>
        private double yRange;

        /// <summary>
        /// Defines the minimum y value.
        /// </summary>
        private double yMin;

        /// <summary>
        /// Defines the maximum y value.
        /// </summary>
        private double yMax;

        /// <summary>
        /// Defines the width.
        /// </summary>
        private double width;

        /// <summary>
        /// Defines the height.
        /// </summary>
        private double height;

        /// <summary>
        /// Initializes a new instance of the <see cref="CoordinateScaler"/> class.
        /// </summary>
        /// <param name="xAxis">The settings of the x axis.</param>
        /// <param name="yAxis">The settings of the y axis.</param>
        /// <param name="width">The width.</param>
        /// <param name="height">The height.</param>
        /// <exception cref="ArgumentNullException">
        /// Is raised if...
        /// ...the x axis is null or
        /// ...the y axis is null.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Is raised if...
        /// ...the width is less than 1 or
        /// ...the height is less than 1.
        /// </exception>
        public CoordinateScaler(AxisSettings xAxis, AxisSettings yAxis, double width, double height)
        {
            Validator.NotNull(xAxis, nameof(xAxis));
            Validator.NotNull(yAxis, nameof(yAxis));
            Validator.NotLower(width, 1, nameof(width));
            Validator.NotLower(height, 1, nameof(height));
            this.xMin = xAxis.LowerLimit;
            this.xMax = xAxis.UpperLimit;
            this.xRange = this.xMax - this.xMin;
            this.yMin = yAxis.LowerLimit;
            this.yMax = yAxis.UpperLimit;
            this.yRange = this.yMax - this.yMin;
            this.width = width;
            this.height = height;
        }

        /// <summary>
        /// Scales a x value.
        /// </summary>
        /// <param name="x">The x value to scale.</param>
        /// <returns>The scaled x value.</returns>
        public double ScaleX(double x)
        {
            return (x - this.xMin) * (this.width / this.xRange);
        }

        /// <summary>
        /// Scales a y value.
        /// </summary>
        /// <param name="y">The y value to scale.</param>
        /// <returns>The scaled y value.</returns>
        public double ScaleY(double y)
        {
            return this.height - ((y - this.yMin) * (this.height / this.yRange));
        }
    }
}
