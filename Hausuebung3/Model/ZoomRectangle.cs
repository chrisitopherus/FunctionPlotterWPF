//-----------------------------------------------------------------------
// <copyright file="ZoomRectangle.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the ZoomRectangle class which represents zoom rectangle.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.Model
{
    using System;
    using System.Windows;
    using Hausuebung3.Helper;
    using Hausuebung3.Model.Settings;

    /// <summary>
    /// Defines the <see cref="ZoomRectangle" /> which represents zoom rectangle.
    /// </summary>
    public class ZoomRectangle
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ZoomRectangle"/> class.
        /// </summary>
        /// <param name="origin">The origin of the rectangle.</param>
        /// <param name="rectWidth">The width of the rectangle.</param>
        /// <param name="rectHeight">The height of rectangle.</param>
        /// <param name="width">The width of the view.</param>
        /// <param name="height">The height of the view.</param>
        public ZoomRectangle(Point origin, double rectWidth, double rectHeight, double width, double height)
        {
            this.RelativeXOffset = origin.X / width;
            this.RelativeYOffset = origin.Y / height;
            this.RelativeWidth = rectWidth / width;
            this.RelativeHeight = rectHeight / height;
        }

        /// <summary>
        /// Gets the relative x offset to the view.
        /// </summary>
        /// <value>The relative y offset to the view.</value>
        public double RelativeXOffset { get; private set; }

        /// <summary>
        /// Gets the relative y offset to the view.
        /// </summary>
        /// <value>The relative y offset to the view.</value>
        public double RelativeYOffset { get; private set; }

        /// <summary>
        /// Gets the relative width of the rectangle.
        /// </summary>
        /// <value>The relative width of the rectangle.</value>
        public double RelativeWidth { get; private set; }

        /// <summary>
        /// Gets the relative height of the rectangle.
        /// </summary>
        /// <value>The relative height of the rectangle.</value>
        public double RelativeHeight { get; private set; }

        /// <summary>
        /// The Transforms a given x axis to the relative rectangle.
        /// </summary>
        /// <param name="axis">The x axis to transform.</param>
        /// <param name="width">The width of the view.</param>
        /// <returns>The transformed x axis.</returns>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the axis is null.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Is raised if the width is less than 0.
        /// </exception>
        public AxisSettings TransformXAxis(AxisSettings axis, double width)
        {
            Validator.NotNull(axis, nameof(axis));
            Validator.NotLower(width, 0, nameof(width));
            double xRange = axis.UpperLimit - axis.LowerLimit;
            double xScale = width / xRange;

            return new AxisSettings(
                axis.Color,
                axis.LowerLimit + (width * this.RelativeXOffset / xScale),
                axis.LowerLimit + (((width * this.RelativeXOffset) + (this.RelativeWidth * width)) / xScale),
                axis.Visibility,
                axis.Grid);
        }

        /// <summary>
        /// The Transforms a given y axis to the relative rectangle.
        /// </summary>
        /// <param name="axis">The y axis to transform.</param>
        /// <param name="height">The height of the view.</param>
        /// <returns>The transformed y axis.</returns>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the axis is null.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Is raised if the height is less than 0.
        /// </exception>
        public AxisSettings TransformYAxis(AxisSettings axis, double height)
        {
            Validator.NotNull(axis, nameof(axis));
            Validator.NotLower(height, 0, nameof(height));
            double yRange = axis.UpperLimit - axis.LowerLimit;
            double yScale = height / yRange;

            return new AxisSettings(
                axis.Color,
                axis.UpperLimit - (((height * this.RelativeYOffset) + (this.RelativeHeight * height)) / yScale),
                axis.UpperLimit - (height * this.RelativeYOffset / yScale),
                axis.Visibility,
                axis.Grid);
        }

        /// <summary>
        /// Updates the current rectangle with a new relative rectangle.
        /// </summary>
        /// <param name="origin">The origin of the new rectangle.</param>
        /// <param name="rectWidth">The width of the new rectangle.</param>
        /// <param name="rectHeight">The height of the new rectangle.</param>
        /// <param name="width">The width of the view.</param>
        /// <param name="height">The height of the view.</param>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Is raised if...
        /// ...the width is less than 0 or
        /// ...the height is less than 0.
        /// </exception>
        public void Update(Point origin, double rectWidth, double rectHeight, double width, double height)
        {
            Validator.NotLower(width, 0, nameof(width));
            Validator.NotLower(height, 0, nameof(height));
            double newRelativeXOffset = origin.X / width;
            double newRelativeYOffset = origin.Y / height;
            double newRelativeWidth = rectWidth / width;
            double newRelativeHeight = rectHeight / height;

            // Update the current relative position and dimensions based on the new zoom
            this.RelativeXOffset = this.RelativeXOffset + (this.RelativeWidth * newRelativeXOffset);
            this.RelativeYOffset = this.RelativeYOffset + (this.RelativeHeight * newRelativeYOffset);
            this.RelativeWidth *= newRelativeWidth;
            this.RelativeHeight *= newRelativeHeight;
        }
    }
}
