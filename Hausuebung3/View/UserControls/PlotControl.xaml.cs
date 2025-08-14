//-----------------------------------------------------------------------
// <copyright file="PlotControl.xaml.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the PlotControl class which represents the interactionlogic for the plot control.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.View.UserControls
{
    using System;
    using System.ComponentModel;
    using System.Runtime.CompilerServices;
    using System.Windows;
    using System.Windows.Controls;
    using System.Windows.Input;
    using System.Windows.Media;
    using System.Windows.Shapes;
    using Hausuebung3.Helper;
    using Hausuebung3.Model;
    using Hausuebung3.Model.Functions;
    using Hausuebung3.Model.Settings;
    using Hausuebung3.ViewModel.Command;
    using Hausuebung3.ViewModel.Plot;

    /// <summary>
    /// Defines the <see cref="AxisSettingsControl"/> which represents the interaction logic for the plot control.
    /// </summary>
    public partial class PlotControl : UserControl, INotifyPropertyChanged
    {
        /// <summary>
        /// Defines the settings dependency property.
        /// </summary>
        public static readonly DependencyProperty SettingsProperty
            = DependencyProperty.Register(
                "Settings",
                typeof(PlotSettings),
                typeof(PlotControl),
                new FrameworkPropertyMetadata(OnSettingsChanged));

        /// <summary>
        /// Defines the point where the zoom rectangle started.
        /// </summary>
        private Point mouseDownPoint = new Point(-1, -1);

        /// <summary>
        /// Defines the zoom rectangle.
        /// </summary>
        private Rectangle zoomRectangle;

        /// <summary>
        /// Defines the plot controller.
        /// </summary>
        private PlotController plotController;

        /// <summary>
        /// Defines the plot drawer.
        /// </summary>
        private PlotDrawer plotDrawer;

        /// <summary>
        /// Defines the function evaluator.
        /// </summary>
        private FunctionEvaluator functionEvaluator;

        /// <summary>
        /// Defines the wheel animator.
        /// </summary>
        private WheelAnimator wheelAnimator;

        /// <summary>
        /// Defines the animation manager.
        /// </summary>
        private WheelAnimationManager animationManager;

        /// <summary>
        /// Defines the function to animate.
        /// </summary>
        private FunctionConfiguration functionToAnimate;

        /// <summary>
        /// Defines the reset zoom command.
        /// </summary>
        private ActionCommand resetZoomCommand;

        /// <summary>
        /// Defines the start animation command.
        /// </summary>
        private ActionParameterCommand<FunctionConfiguration> startAnimationCommand;

        /// <summary>
        /// Defines the redraw command.
        /// </summary>
        private ActionCommand redrawCommand;

        /// <summary>
        /// Initializes a new instance of the <see cref="PlotControl"/> class.
        /// </summary>
        public PlotControl()
        {
            this.InitializeComponent();
            this.plotController = new PlotController();
            this.plotDrawer = new PlotDrawer(this.plotCanvas);
            this.functionEvaluator = new FunctionEvaluator();
            this.wheelAnimator = new WheelAnimator(this.plotCanvas, this.wheel, new WheelAnimatorSettings(20000, 1000));
            this.animationManager = new WheelAnimationManager(this.wheelAnimator);
            this.InitializeCommands();
        }

        /// <summary>
        /// Is fired if a property changed.
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// Gets or sets the settings.
        /// </summary>
        /// <value>The settings.</value>
        public PlotSettings Settings
        {
            get
            {
                return (PlotSettings)this.GetValue(SettingsProperty);
            }

            set
            {
                this.SetValue(SettingsProperty, value);
            }
        }

        /// <summary>
        /// Gets the reset zoom command.
        /// </summary>
        /// <value>The reset zoom command.</value>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the command is null.
        /// </exception>
        public ActionCommand ResetZoomCommand
        {
            get
            {
                return this.resetZoomCommand;
            }

            private set
            {
                Validator.NotNull(value, nameof(this.ResetZoomCommand));
                this.resetZoomCommand = value;
            }
        }

        /// <summary>
        /// Gets the start animation command.
        /// </summary>
        /// <value>The start animation command.</value>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the command is null.
        /// </exception>
        public ActionParameterCommand<FunctionConfiguration> StartAnimationCommand
        {
            get
            {
                return this.startAnimationCommand;
            }

            private set
            {
                Validator.NotNull(value, nameof(this.StartAnimationCommand));
                this.startAnimationCommand = value;
            }
        }

        /// <summary>
        /// Gets the redraw command.
        /// </summary>
        /// <value>The redraw command.</value>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the command is null.
        /// </exception>
        public ActionCommand RedrawCommand
        {
            get
            {
                return this.redrawCommand;
            }

            private set
            {
                Validator.NotNull(value, nameof(this.RedrawCommand));
                this.redrawCommand = value;
            }
        }

        /// <summary>
        /// Gets or sets the function to animate.
        /// </summary>
        /// <value>The function to animate.</value>
        public FunctionConfiguration FunctionToAnimate
        {
            get
            {
                return this.functionToAnimate;
            }

            set
            {
                this.functionToAnimate = value;
                this.FireOnPropertyChanged();
            }
        }

        /// <summary>
        /// Fires the <see cref="PropertyChanged"/> event, which should be fired if a property changed.
        /// </summary>
        /// <param name="propertyName">The name of the property.</param>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the property name is null.
        /// </exception>
        protected virtual void FireOnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            Validator.NotNull(propertyName, nameof(propertyName));
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>
        /// Handles the settings changes.
        /// </summary>
        /// <param name="d">The dependency object.</param>
        /// <param name="e">The event arguments.</param>
        private static void OnSettingsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var plot = (PlotControl)d;
            plot.Settings.FunctionConfigs.OnUpdate += plot.FunctionOnUpdateHandler;
            plot.Settings.FunctionConfigs.CollectionChanged += plot.FunctionOnUpdateHandler;
            plot.RedrawPlot();
        }

        /// <summary>
        /// Initializes the commands.
        /// </summary>
        private void InitializeCommands()
        {
            this.ResetZoomCommand = new ActionCommand(
                this.ResetZoom,
                () => this.Settings?.Zoom?.IsActive ?? false);
            this.StartAnimationCommand = new ActionParameterCommand<FunctionConfiguration>(
                this.AnimateWheelOnFunction,
                () =>
                {
                    if (this.Settings == null)
                    {
                        return false;
                    }

                    return this.FunctionToAnimate != null && this.FunctionToAnimate.Visibility && !this.Settings.Zoom.IsActive;
                });
            this.RedrawCommand = new ActionCommand(
                this.RedrawPlot,
                () => true);
        }

        /// <summary>
        /// Redraws the plot.
        /// </summary>
        private void RedrawPlot()
        {
            if (this.Settings == null)
            {
                return;
            }

            this.animationManager.StopAllAnimations();

            this.plotCanvas.Children.Clear();

            var data = this.functionEvaluator.CalculateFunctionValues(
                this.Settings.FunctionConfigs,
                this.Settings.XAxis.LowerLimit,
                this.Settings.XAxis.UpperLimit,
                this.plotCanvas.ActualWidth);

            this.plotController.Adjust(this.Settings, data);
            this.plotDrawer.Draw(this.Settings, data);
        }

        /// <summary>
        /// Handles when the plot resizes.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The event arguments.</param>
        private void OnResizeHandler(object sender, SizeChangedEventArgs e)
        {
            this.RedrawPlot();
        }

        /// <summary>
        /// Starts an animation.
        /// </summary>
        /// <param name="config">The config of function.</param>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the config is null.
        /// </exception>
        private void AnimateWheelOnFunction(FunctionConfiguration config)
        {
            Validator.NotNull(config, nameof(config));
            this.animationManager.StartNewAnimation(config.Function, this.Settings);
        }

        /// <summary>
        /// Handles function changes.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The event arguments.</param>
        private void FunctionOnUpdateHandler(object sender, EventArgs e)
        {
            this.RedrawPlot();
        }

        /// <summary>
        /// Resets the zoom.
        /// </summary>
        private void ResetZoom()
        {
            this.Settings.Zoom.IsActive = false;
            this.Settings.Zoom.ZoomRectangle = null;
            this.RedrawPlot();
        }

        /// <summary>
        /// Handles the mouse down on the canvas.
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/>.</param>
        /// <param name="e">The e<see cref="MouseButtonEventArgs"/>.</param>
        private void MouseDownHandler(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                this.mouseDownPoint = e.GetPosition(this.plotCanvas);
                this.zoomRectangle = new Rectangle
                {
                    Stroke = Brushes.Black,
                    StrokeThickness = 1,
                    StrokeDashArray = new DoubleCollection(new double[] { 4, 4 }),
                    Width = 0,
                    Height = 0
                };
                this.plotCanvas.Children.Add(this.zoomRectangle);
                Canvas.SetLeft(this.zoomRectangle, this.mouseDownPoint.X);
                Canvas.SetTop(this.zoomRectangle, this.mouseDownPoint.Y);
            }
        }

        /// <summary>
        /// Handles the mouse move event on the canvas.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The event arguments.</param>
        private void MouseMoveHandler(object sender, MouseEventArgs e)
        {
            if (this.mouseDownPoint.X != -1 && this.mouseDownPoint.Y != -1)
            {
                Point currentMousePoint = e.GetPosition(this.plotCanvas);
                double width = Math.Abs(currentMousePoint.X - this.mouseDownPoint.X);
                double height = Math.Abs(currentMousePoint.Y - this.mouseDownPoint.Y);
                this.zoomRectangle.Width = width;
                this.zoomRectangle.Height = height;
                Canvas.SetLeft(this.zoomRectangle, Math.Min(currentMousePoint.X, this.mouseDownPoint.X));
                Canvas.SetTop(this.zoomRectangle, Math.Min(currentMousePoint.Y, this.mouseDownPoint.Y));
            }
        }

        /// <summary>
        /// Handles the mouse up event on the canvas.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The event arguments.</param>
        private void MouseUpHandler(object sender, MouseButtonEventArgs e)
        {
            if (this.mouseDownPoint.X != -1 && this.mouseDownPoint.Y != -1)
            {
                double x = Canvas.GetLeft(this.zoomRectangle);
                double y = Canvas.GetTop(this.zoomRectangle);
                double width = this.zoomRectangle.Width;
                double height = this.zoomRectangle.Height;
                if (this.Settings.Zoom.ZoomRectangle == null)
                {
                    this.Settings.Zoom.ZoomRectangle = new ZoomRectangle(new Point(x, y), width, height, this.plotCanvas.ActualWidth, this.plotCanvas.ActualHeight);
                }
                else
                {
                    this.Settings.Zoom.ZoomRectangle.Update(new Point(x, y), width, height, this.plotCanvas.ActualWidth, this.plotCanvas.ActualHeight);
                }

                this.plotCanvas.Children.Remove(this.zoomRectangle);
                this.zoomRectangle = null;
                this.mouseDownPoint = new Point(-1, -1);
                this.Settings.Zoom.IsActive = true;
                this.RedrawPlot();
            }
        }
    }
}
