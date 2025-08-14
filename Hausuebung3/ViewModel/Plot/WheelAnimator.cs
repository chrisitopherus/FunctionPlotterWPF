//-----------------------------------------------------------------------
// <copyright file="WheelAnimator.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the WheelAnimator class which represents a wheel animator.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.ViewModel.Plot
{
    using System;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;
    using System.Windows.Controls;
    using System.Windows.Media;
    using Hausuebung3.Helper;
    using Hausuebung3.Model.Functions;
    using Hausuebung3.Model.Settings;

    /// <summary>
    /// Defines the <see cref="WheelAnimator" /> which represents a wheel animator.
    /// </summary>
    public class WheelAnimator
    {
        /// <summary>
        /// Defines the canvas.
        /// </summary>
        private Canvas canvas;

        /// <summary>
        /// Defines the wheel image.
        /// </summary>
        private Image wheel;

        /// <summary>
        /// Defines the animation settings.
        /// </summary>
        private WheelAnimatorSettings animationSettings;

        /// <summary>
        /// Initializes a new instance of the <see cref="WheelAnimator"/> class.
        /// </summary>
        /// <param name="canvas">The canvas.</param>
        /// <param name="wheel">The wheel image.</param>
        /// <param name="settings">The animation settings.</param>
        /// <exception cref="ArgumentNullException">
        /// Is raised if...
        /// ...the canvas is null or
        /// ...the wheel image is null or
        /// ...the settings are null.
        /// </exception>
        public WheelAnimator(Canvas canvas, Image wheel, WheelAnimatorSettings settings)
        {
            Validator.NotNull(canvas, nameof(canvas));
            Validator.NotNull(wheel, nameof(wheel));
            Validator.NotNull(settings, nameof(settings));
            Image image = new Image()
            {
                Source = wheel.Source,
                Width = 30,
                Height = 30
            };

            this.canvas = canvas;
            this.wheel = image;
            this.animationSettings = settings;
        }

        /// <summary>
        /// Starts animating the wheel.
        /// </summary>
        /// <param name="plotFunction">The plot function on which basis to animate.</param>
        /// <param name="settings">The settings..</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The animation task.</returns>
        /// <exception cref="ArgumentNullException">
        /// Is raised if...
        /// ...the function is null or
        /// ...the settings are null.
        /// </exception>
        public async Task AnimateWheel(PlotFunction plotFunction, PlotSettings settings, CancellationToken cancellationToken)
        {
            Validator.NotNull(plotFunction, nameof(plotFunction));
            Validator.NotNull(settings, nameof(settings));
            Image wheel = new Image()
            {
                Source = this.wheel.Source,
                Width = this.wheel.Width,
                Height = this.wheel.Height
            };

            this.canvas.Children.Add(wheel);

            double minX = settings.XAxis.LowerLimit;
            double maxX = settings.XAxis.UpperLimit;

            // Defines the steps on the x axis
            double xStep = (maxX - minX) / this.animationSettings.Steps;

            double canvasWidth = this.canvas.ActualWidth;
            double canvasHeight = this.canvas.ActualHeight;

            // Used to scale x relative to the canvas
            double xScale = canvasWidth / (settings.XAxis.UpperLimit - settings.XAxis.LowerLimit);

            // Used to scale y relative to the canvas
            double yScale = canvasHeight / (settings.YAxis.UpperLimit - settings.YAxis.LowerLimit);

            // gets the x values which will be used for the animation
            double[] xAnimationValues = this.GetAnimationXValues(minX, xStep, this.animationSettings.Steps);
            double maxBending = this.GetMaxBending(plotFunction, xAnimationValues);
            try
            {
                foreach (var x in xAnimationValues)
                {
                    // Check if cancellation is requested -> throws exception
                    cancellationToken.ThrowIfCancellationRequested();

                    double y = plotFunction.GetValueAt(x);

                    // Calculates the x position of the wheel on the canvas
                    double xCanvas = (x - settings.XAxis.LowerLimit) * xScale;

                    // Calculates the y position of the wheel on the canvas
                    double yCanvas = canvasHeight - ((y - settings.YAxis.LowerLimit) * yScale);

                    // Moves the wheel
                    Canvas.SetLeft(wheel, xCanvas - (wheel.Width / 2));
                    Canvas.SetTop(wheel, yCanvas - (wheel.Height / 2));

                    double bending = plotFunction.GetBendingAt(x);
                    double rotationAngle = this.CalculateRotationAngle(bending, maxBending);
                    wheel.RenderTransform = new RotateTransform(-rotationAngle, wheel.Width / 2, wheel.Height / 2);
                    await Task.Delay(this.animationSettings.DelayMs, cancellationToken);
                }

                this.canvas.Children.Remove(wheel);
            }
            catch (OperationCanceledException)
            {
                this.canvas.Children.Remove(wheel);
            }
        }

        /// <summary>
        /// Calculates the rotation angle of the wheel..
        /// </summary>
        /// <param name="bending">The current bending.</param>
        /// <param name="maxBending">The maximum bending.</param>
        /// <returns>The rotation angle.</returns>
        private double CalculateRotationAngle(double bending, double maxBending)
        {
            if (maxBending == 0)
            {
                return 0;
            }

            double maxRotationAngle = 90;
            double normalizedBending = bending / maxBending;
            double rotationAngle = normalizedBending * maxRotationAngle;
            return rotationAngle;
        }

        /// <summary>
        /// Gets the animation x values.
        /// </summary>
        /// <param name="min">The minimum x value.</param>
        /// <param name="step">The step size.</param>
        /// <param name="steps">The amount of steps.</param>
        /// <returns>The animation x values.</returns>
        private double[] GetAnimationXValues(double min, double step, int steps)
        {
            double[] xValues = new double[steps];
            Parallel.For(
                0,
                xValues.Length,
                (i) =>
                {
                    xValues[i] = min + (step * i);
                });

            return xValues;
        }

        /// <summary>
        /// Gets the max bending.
        /// </summary>
        /// <param name="function">The function.</param>
        /// <param name="xValues">The values on the x axis.</param>
        /// <returns>The maximum bending.</returns>
        private double GetMaxBending(PlotFunction function, double[] xValues)
        {
            double[] bendings = new double[xValues.Length];
            Parallel.For(
                0,
                xValues.Length,
                (i) =>
                {
                    bendings[i] = function.GetBendingAt(xValues[i]);
                });

            return bendings.Max();
        }
    }
}
