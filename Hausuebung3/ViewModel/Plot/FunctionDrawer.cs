//-----------------------------------------------------------------------
// <copyright file="FunctionDrawer.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the FunctionDrawer class which represents drawer for the functions.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.ViewModel.Plot
{
    using System;
    using System.Collections.Generic;
    using System.Windows;
    using System.Windows.Controls;
    using System.Windows.Media;
    using System.Windows.Shapes;
    using Hausuebung3.Helper;
    using Hausuebung3.Model.Functions;
    using Hausuebung3.Model.Settings;

    /// <summary>
    /// Defines the <see cref="FunctionDrawer" /> which represents drawer for the functions.
    /// </summary>
    public class FunctionDrawer
    {
        /// <summary>
        /// Defines the canvas.
        /// </summary>
        private Canvas canvas;

        /// <summary>
        /// Initializes a new instance of the <see cref="FunctionDrawer"/> class.
        /// </summary>
        /// <param name="canvas">The canvas.</param>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the canvas is null.
        /// </exception>
        public FunctionDrawer(Canvas canvas)
        {
            Validator.NotNull(canvas, nameof(canvas));
            this.canvas = canvas;
        }

        /// <summary>
        /// Draws specified functions.
        /// </summary>
        /// <param name="functionData">The data of the functions to draw.</param>
        /// <param name="xAxis">The <see cref="AxisSettings"/> for the x-axis.</param>
        /// <param name="yAxis">The <see cref="AxisSettings"/> for the y-axis.</param>
        /// <exception cref="ArgumentNullException">
        /// Is raised if...
        /// ...the function data is null or
        /// ...the x axis settings are null or
        /// ...the y axis settings are null.
        /// </exception>
        public void Draw(IEnumerable<FunctionData> functionData, AxisSettings xAxis, AxisSettings yAxis)
        {
            Validator.NotNull(functionData, nameof(functionData));
            Validator.NotNull(xAxis, nameof(xAxis));
            Validator.NotNull(yAxis, nameof(yAxis));
            foreach (var data in functionData)
            {
                this.Draw(data, xAxis, yAxis);
            }
        }

        /// <summary>
        /// Draws a single function.
        /// </summary>
        /// <param name="data">The data of the function.</param>
        /// <param name="xAxis">The x axis.</param>
        /// <param name="yAxis">The y axis.</param>
        /// <exception cref="ArgumentNullException">
        /// Is raised if...
        /// ...the function data is null or
        /// ...the x axis settings are null or
        /// ...the y axis settings are null.
        /// </exception>
        public void Draw(FunctionData data, AxisSettings xAxis, AxisSettings yAxis)
        {
            Validator.NotNull(data, nameof(data));
            Validator.NotNull(xAxis, nameof(xAxis));
            Validator.NotNull(yAxis, nameof(yAxis));
            double canvasWidth = this.canvas.ActualWidth;
            double canvasHeight = this.canvas.ActualHeight;
            CoordinateScaler coordinateScaler = new CoordinateScaler(xAxis, yAxis, canvasWidth, canvasHeight);

            if (data.Configuration.Visibility)
            {
                PathGeometry pathGeometry = new PathGeometry();
                PathFigure pathFigure = new PathFigure();
                PolyLineSegment polyLineSegment = new PolyLineSegment();

                foreach (var point in data.Values)
                {
                    if (point.Y == double.NaN)
                    {
                        continue;
                    }

                    double xCanvas = coordinateScaler.ScaleX(point.X);
                    double yCanvas;
                    if (yAxis.LowerLimit != yAxis.UpperLimit)
                    {
                        yCanvas = coordinateScaler.ScaleY(point.Y);
                    }
                    else
                    {
                        if (yAxis.UpperLimit > 0)
                        {
                            yCanvas = 1;
                        }
                        else if (yAxis.LowerLimit < 0)
                        {
                            yCanvas = canvasHeight - 1;
                        }
                        else
                        {
                            yCanvas = canvasHeight / 2;
                        }
                    }

                    polyLineSegment.Points.Add(new Point(xCanvas, yCanvas));
                }

                pathFigure.StartPoint = polyLineSegment.Points[0];
                pathFigure.Segments.Add(polyLineSegment);
                pathGeometry.Figures.Add(pathFigure);
                Path functionPath = new Path
                {
                    Stroke = data.Configuration.Color,
                    StrokeThickness = data.Configuration.LineWidth,
                    Data = pathGeometry
                };

                this.canvas.Children.Add(functionPath);
            }
        }
    }
}
