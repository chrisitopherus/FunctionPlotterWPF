//-----------------------------------------------------------------------
// <copyright file="PlotFunction.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the PlotFunction class which represents a function that can be plotted.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.Model.Functions
{
    using System;
    using System.Collections.Generic;
    using System.Windows;
    using Hausuebung3.Helper;

    /// <summary>
    /// Defines the <see cref="PlotFunction" /> which represents a function that can be plotted.
    /// </summary>
    public abstract class PlotFunction : NotifyPropertyChanged, INotifyUpdate<EventArgs>
    {
        /// <summary>
        /// Defines the name.
        /// </summary>
        private string name;

        /// <summary>
        /// Defines the parameters.
        /// </summary>
        private ObservablePropertyCollection<FunctionParameter> parameters;

        /// <summary>
        /// Initializes a new instance of the <see cref="PlotFunction"/> class.
        /// </summary>
        /// <param name="name">The name of the function.</param>
        /// <param name="type">The type of the function.</param>
        /// <param name="parameters">The parameters of the function.</param>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the name is null.
        /// </exception>
        public PlotFunction(string name, FunctionType type, IEnumerable<FunctionParameter> parameters = null)
        {
            this.Name = name;
            this.Type = type;
            this.Parameters = new ObservablePropertyCollection<FunctionParameter>(parameters ?? new FunctionParameter[0]);
            this.Parameters.CollectionChanged += this.ParametersChangedHandler;
            this.Parameters.OnUpdate += this.ParametersChangedHandler;
        }

        /// <summary>
        /// Is fired on any update.
        /// </summary>
        public event EventHandler<EventArgs> OnUpdate;

        /// <summary>
        /// Gets the type of the function.
        /// </summary>
        /// <value>The type of the function.</value>
        public FunctionType Type { get; private set; }

        /// <summary>
        /// Gets or sets the name of the function.
        /// </summary>
        /// <value>The name of the function.</value>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the name is null.
        /// </exception>
        public string Name
        {
            get
            {
                return this.name;
            }

            set
            {
                Validator.NotNull(value, nameof(this.Name));
                this.name = value;
                this.FireOnPropertyChanged();
                this.UpdateSignature();
            }
        }

        /// <summary>
        /// Gets the signature of the function.
        /// </summary>
        /// <value>The signature of the function.</value>
        public string Signature
        {
            get
            {
                return $"{this.Name}(x): {this.CreateSignature()}";
            }
        }

        /// <summary>
        /// Gets or sets the parameters.
        /// </summary>
        /// <value>The parameters.</value>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the parameters are null.
        /// </exception>
        public ObservablePropertyCollection<FunctionParameter> Parameters
        {
            get
            {
                return this.parameters;
            }

            protected set
            {
                Validator.NotNull(value, nameof(this.Parameters));
                this.parameters = value;
                this.FireOnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets the function value at a given x.
        /// </summary>
        /// <param name="x">The x position.</param>
        /// <returns>The function value at <paramref name="x"/>.</returns>
        public double GetValueAt(double x)
        {
            return this.Function(x);
        }

        /// <summary>
        /// Gets the bending value of the function at a given x.
        /// </summary>
        /// <param name="x">The x position.</param>
        /// <returns>The bending of the function at <paramref name="x"/>.</returns>
        public abstract double GetBendingAt(double x);

        /// <summary>
        /// Gets the function values within a specified range.
        /// </summary>
        /// <param name="min">The minimum x.</param>
        /// <param name="max">The maximum x.</param>
        /// <param name="width">The width of the view.</param>
        /// <returns>The calculated points.</returns>
        public IEnumerable<Point> GetValuesAt(double min, double max, double width)
        {
            double stepSize = (max - min) / width;
            var values = new List<Point>();
            for (double i = min; i <= max; i += stepSize)
            {
                values.Add(new Point(i, this.GetValueAt(i)));
            }

            return values;
        }

        /// <summary>
        /// Creates the signature of the function.
        /// </summary>
        /// <returns>The signature.</returns>
        public abstract string CreateSignature();

        /// <summary>
        /// Updates the signature by notifying that it changed.
        /// </summary>
        protected void UpdateSignature()
        {
            this.FireOnPropertyChanged("Signature");
        }

        /// <summary>
        /// Defines the function.
        /// </summary>
        /// <param name="x">The x position.</param>
        /// <returns>The calculated function value at <paramref name="x"/>.</returns>
        protected abstract double Function(double x);

        /// <summary>
        /// Fires the <see cref="OnUpdate"/> event.
        /// </summary>
        /// <param name="e">The event arguments.</param>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the event arguments are null.
        /// </exception>
        protected virtual void FireOnUpdate(EventArgs e)
        {
            Validator.NotNull(e, nameof(e));
            this.OnUpdate?.Invoke(this, e);
        }

        /// <summary>
        /// Handler for parameter changes.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The event arguments.</param>
        private void ParametersChangedHandler(object sender, EventArgs e)
        {
            this.FireOnPropertyChanged(nameof(this.Parameters));
            this.FireOnPropertyChanged(nameof(this.Signature));
            this.FireOnUpdate(EventArgs.Empty);
        }
    }
}
