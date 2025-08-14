//-----------------------------------------------------------------------
// <copyright file="PlotDrawer.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the PlotDrawer class which represents a drawer for the plot.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.ViewModel.Plot
{
    using System;
    using System.Windows.Controls;
    using Hausuebung3.Helper;
    using Hausuebung3.Model.Functions;
    using Hausuebung3.Model.Settings;

    /// <summary>
    /// Defines the <see cref="PlotDrawer" /> which represents a drawer for the plot.
    /// </summary>
    public class PlotDrawer
    {
        /// <summary>
        /// Defines the canvas.
        /// </summary>
        private Canvas canvas;

        /// <summary>
        /// Defines the axis drawer.
        /// </summary>
        private AxisDrawer axisDrawer;

        /// <summary>
        /// Defines the function drawer.
        /// </summary>
        private FunctionDrawer functionDrawer;

        /// <summary>
        /// Initializes a new instance of the <see cref="PlotDrawer"/> class.
        /// </summary>
        /// <param name="canvas">The canvas.</param>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the canvas is null.
        /// </exception>
        public PlotDrawer(Canvas canvas)
        {
            Validator.NotNull(canvas, nameof(canvas));
            this.canvas = canvas;
            this.axisDrawer = new AxisDrawer(canvas);
            this.functionDrawer = new FunctionDrawer(canvas);
        }

        /// <summary>
        /// Draws the given functions.
        /// </summary>
        /// <param name="settings">The settings.</param>
        /// <param name="functionData">The data about the functions.</param>
        /// <exception cref="ArgumentNullException">
        /// Is raised if...
        /// ...the settings are null or
        /// ...the function data is null.
        /// </exception>
        public void Draw(PlotSettings settings, FunctionData[] functionData)
        {
            Validator.NotNull(settings, nameof(settings));
            Validator.NotNull(functionData, nameof(functionData));
            double width = this.canvas.ActualWidth;
            double height = this.canvas.ActualHeight;

            AxisSettings xAxis = settings.XAxis;
            AxisSettings yAxis = settings.YAxis;
            if (settings.Zoom.IsActive)
            {
                xAxis = settings.Zoom.ZoomRectangle.TransformXAxis(xAxis, width);
                yAxis = settings.Zoom.ZoomRectangle.TransformYAxis(yAxis, height);
            }

            this.axisDrawer.DrawAxes(xAxis, yAxis, settings.Zoom);
            this.functionDrawer.Draw(functionData, xAxis, yAxis);
        }
    }
}
