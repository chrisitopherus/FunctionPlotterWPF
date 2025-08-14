//-----------------------------------------------------------------------
// <copyright file="AxisDrawer.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the AxisDrawer class which represents drawer for the axes.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.ViewModel.Plot
{
    using System;
    using System.Windows;
    using System.Windows.Controls;
    using System.Windows.Shapes;
    using Hausuebung3.Helper;
    using Hausuebung3.Model;
    using Hausuebung3.Model.Settings;

    /// <summary>
    /// Defines the <see cref="AxisDrawer" /> which represents drawer for the axes.
    /// </summary>
    public class AxisDrawer
    {
        /// <summary>
        /// Defines the canvas.
        /// </summary>
        private Canvas canvas;

        /// <summary>
        /// Defines the controller for the grid.
        /// </summary>
        private GridController gridController = new GridController();

        /// <summary>
        /// Initializes a new instance of the <see cref="AxisDrawer"/> class.
        /// </summary>
        /// <param name="canvas">The canvas on which the axes should be drew.</param>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the canvas is null.
        /// </exception>
        public AxisDrawer(Canvas canvas)
        {
            Validator.NotNull(canvas, nameof(canvas));
            this.canvas = canvas;
        }

        /// <summary>
        /// Draws the x and y axes.
        /// </summary>
        /// <param name="xAxis">The <see cref="AxisSettings"/> for the x-axis.</param>
        /// <param name="yAxis">The <see cref="AxisSettings"/> for the y-axis.</param>
        /// <param name="zoom">The zoom<see cref="ZoomSettings"/>.</param>
        /// <exception cref="ArgumentNullException">
        /// Is raised if...
        /// ...the x axis is null or
        /// ...the y axis is null or
        /// ...the zoom is null.
        /// </exception>
        public void DrawAxes(AxisSettings xAxis, AxisSettings yAxis, ZoomSettings zoom)
        {
            Validator.NotNull(xAxis, nameof(xAxis));
            Validator.NotNull(yAxis, nameof(yAxis));
            Validator.NotNull(zoom, nameof(zoom));

            double canvasWidth = this.canvas.ActualWidth;
            double canvasHeight = this.canvas.ActualHeight;
            Point origin = this.GetOrigin(canvasWidth, canvasHeight, xAxis, yAxis);

            var xEndpoints = new Track(
                new Point(0, origin.Y),
                new Point(canvasWidth, origin.Y));
            var yEndpoints = new Track(
                new Point(origin.X, 0),
                new Point(origin.X, canvasHeight));

            this.DrawGridLines(xAxis, yAxis, canvasWidth, canvasHeight, zoom);

            // Check if the start of the x-axis is outside the view
            if (xEndpoints.Start.Y >= 0 && xEndpoints.Start.Y <= canvasHeight)
            {
                this.DrawAxis(xAxis, xEndpoints);
            }

            // Check if the start of the y-axis is outside the view
            if (yEndpoints.Start.X <= canvasWidth && yEndpoints.Start.X >= 0)
            {
                this.DrawAxis(yAxis, yEndpoints);
            }
        }

        /// <summary>
        /// Draws a single axis at a given position.
        /// </summary>
        /// <param name="axis">The <see cref="AxisSettings"/> for the axis.</param>
        /// <param name="track">The track of the axis.</param>
        /// <exception cref="ArgumentNullException">
        /// Is raised if...
        /// ...the axis is null or
        /// ...the track is null.
        /// </exception>
        public void DrawAxis(AxisSettings axis, Track track)
        {
            Validator.NotNull(axis, nameof(axis));
            Validator.NotNull(track, nameof(track));
            if (axis.Visibility)
            {
                Line line = new Line
                {
                    X1 = track.Start.X,
                    Y1 = track.Start.Y,
                    X2 = track.End.X,
                    Y2 = track.End.Y,
                    Stroke = axis.Color,
                    StrokeThickness = 2
                };

                this.canvas.Children.Add(line);
            }
        }

        /// <summary>
        /// Draws the grid lines.
        /// </summary>
        /// <param name="xAxis">The x axis.</param>
        /// <param name="yAxis">The y axis.</param>
        /// <param name="width">The width of the canvas.</param>
        /// <param name="height">The height of the canvas.</param>
        /// <param name="zoom">The zoom settings.</param>
        /// <exception cref="ArgumentNullException">
        /// Is raised if...
        /// ...the x axis is null or
        /// ...the y axis is null or
        /// ...the zoom settings are null.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Is raised if...
        /// ...the width is less than 0 or
        /// ...the height is less than 0.
        /// </exception>
        private void DrawGridLines(AxisSettings xAxis, AxisSettings yAxis, double width, double height, ZoomSettings zoom)
        {
            Validator.NotNull(xAxis, nameof(xAxis));
            Validator.NotNull(yAxis, nameof(yAxis));
            Validator.NotNull(zoom, nameof(zoom));
            Validator.NotLower(width, 0, nameof(width));
            Validator.NotLower(height, 0, nameof(height));

            if (xAxis.Grid.Visibility)
            {
                GridLineInformation verticalGridInformation = this.gridController.CreateVerticalGridInformation(xAxis, width);
                for (int i = 0; i < verticalGridInformation.Count; i++)
                {
                    double x = verticalGridInformation.Start + (i * verticalGridInformation.StepSize * verticalGridInformation.Scale);
                    Line gridLine = new Line
                    {
                        X1 = x,
                        Y1 = 0,
                        X2 = x,
                        Y2 = height,
                        Stroke = xAxis.Grid.Color,
                        StrokeThickness = xAxis.Grid.LineWidth
                    };

                    this.canvas.Children.Add(gridLine);
                }
            }

            if (yAxis.Grid.Visibility)
            {
                GridLineInformation horizontalGridInformation = this.gridController.CreateHorizontalGridInformation(yAxis, height, zoom.IsActive);
                for (int i = 0; i < horizontalGridInformation.Count; i++)
                {
                    double y = horizontalGridInformation.Start + (i * horizontalGridInformation.StepSize * horizontalGridInformation.Scale);
                    Line gridLine = new Line
                    {
                        X1 = 0,
                        Y1 = y,
                        X2 = width,
                        Y2 = y,
                        Stroke = yAxis.Grid.Color,
                        StrokeThickness = yAxis.Grid.LineWidth
                    };

                    this.canvas.Children.Add(gridLine);
                }
            }
        }

        /// <summary>
        /// Gets the origin of the axes.
        /// </summary>
        /// <param name="width">Width of the view.</param>
        /// <param name="height">Height of the view.</param>
        /// <param name="xAxis">The <see cref="AxisSettings"/> for the x-axis.</param>
        /// <param name="yAxis">The <see cref="AxisSettings"/> for the y-axis.</param>
        /// <returns>The Origin of the axes.</returns>
        /// <exception cref="ArgumentNullException">
        /// Is raised if...
        /// ...the x axis is null or
        /// ...the y axis is null.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Is raised if...
        /// ...the width is less than 0 or
        /// ...the height is less than 0.
        /// </exception>
        private Point GetOrigin(double width, double height, AxisSettings xAxis, AxisSettings yAxis)
        {
            Validator.NotLower(width, 0, nameof(width));
            Validator.NotLower(height, 0, nameof(height));
            Validator.NotNull(xAxis, nameof(xAxis));
            Validator.NotNull(yAxis, nameof(yAxis));

            var point = new Point(
                this.GetXOfYAxis(width, xAxis.LowerLimit, xAxis.UpperLimit),
                this.GetYOfXAxis(height, yAxis.LowerLimit, yAxis.UpperLimit));
            return point;
        }

        /// <summary>
        /// Gets the x position of the y axis relative to a given width.
        /// </summary>
        /// <param name="width">Width of the view.</param>
        /// <param name="min">Minimum value of the x axis.</param>
        /// <param name="max">Maximum value of the x axis.</param>
        /// <returns>The x position of the y axis.</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Is raised if the width is less than 0.
        /// </exception>
        private double GetXOfYAxis(double width, double min, double max)
        {
            Validator.NotLower(width, 0, nameof(width));
            if (min > 0 || max < 0)
            {
                return -1;
            }

            double range = max - min;
            return Math.Abs(width / range * min);
        }

        /// <summary>
        /// Gets the y position of the x axis relative to a given height.
        /// </summary>
        /// <param name="height">Height of the view.</param>
        /// <param name="min">Minimum value of the y axis.</param>
        /// <param name="max">Maximum value of the y axis.</param>
        /// <returns>The y position of the x axis.</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Is raised if the height is less than 0.
        /// </exception>
        private double GetYOfXAxis(double height, double min, double max)
        {
            Validator.NotLower(height, 1, nameof(height));
            if (min > 0 || max < 0)
            {
                return -1;
            }

            double range = max - min;
            return Math.Abs(height / range * max);
        }
    }
}
