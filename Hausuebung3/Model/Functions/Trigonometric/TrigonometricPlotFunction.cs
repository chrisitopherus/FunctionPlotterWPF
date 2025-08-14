//-----------------------------------------------------------------------
// <copyright file="TrigonometricPlotFunction.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the TrigonometricPlotFunction class which represents a trigonometric function.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.Model.Functions.Trigonometric
{
    using System;
    using Hausuebung3.Helper;

    /// <summary>
    /// Defines the <see cref="TrigonometricPlotFunction" /> which represents a trigonometric function.
    /// </summary>
    public abstract class TrigonometricPlotFunction : PlotFunction
    {
        /// <summary>
        /// Defines the a coefficient.
        /// </summary>
        private FunctionParameter a;

        /// <summary>
        /// Defines the b coefficient.
        /// </summary>
        private FunctionParameter b;

        /// <summary>
        /// Defines the c coefficient.
        /// </summary>
        private FunctionParameter c;

        /// <summary>
        /// Initializes a new instance of the <see cref="TrigonometricPlotFunction"/> class.
        /// </summary>
        /// <param name="name">The name of the function.</param>
        /// <param name="type">The type of the function.</param>
        /// <param name="a">The a coefficient.</param>
        /// <param name="b">The b coefficient.</param>
        /// <param name="c">The c coefficient.</param>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the name is null.
        /// </exception>
        public TrigonometricPlotFunction(string name, FunctionType type, double a, double b, double c)
            : base(name, type)
        {
            this.A = new FunctionParameter("a", a);
            this.B = new FunctionParameter("b", b);
            this.C = new FunctionParameter("c", c);
            this.Parameters.Add(this.A);
            this.Parameters.Add(this.B);
            this.Parameters.Add(this.C);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TrigonometricPlotFunction"/> class.
        /// </summary>
        /// <param name="name">The name of the function.</param>
        /// <param name="type">The type of the function.</param>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the name is null.
        /// </exception>
        public TrigonometricPlotFunction(string name, FunctionType type)
            : base(name, type)
        {
            this.A = new FunctionParameter("a");
            this.B = new FunctionParameter("b");
            this.C = new FunctionParameter("c");
            this.Parameters.Add(this.A);
            this.Parameters.Add(this.B);
            this.Parameters.Add(this.C);
        }

        /// <summary>
        /// Gets or sets the a coefficient.
        /// </summary>
        /// <value>The a coefficient.</value>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the coefficient is null.
        /// </exception>
        public FunctionParameter A
        {
            get
            {
                return this.a;
            }

            protected set
            {
                Validator.NotNull(value, nameof(this.A));
                this.a = value;
                this.FireOnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets the b coefficient.
        /// </summary>
        /// <value>The b coefficient.</value>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the coefficient is null.
        /// </exception>
        public FunctionParameter B
        {
            get
            {
                return this.b;
            }

            protected set
            {
                Validator.NotNull(value, nameof(this.B));
                this.b = value;
                this.FireOnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets the c coefficient.
        /// </summary>
        /// <value>The c coefficient.</value>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the coefficient is null.
        /// </exception>
        public FunctionParameter C
        {
            get
            {
                return this.c;
            }

            protected set
            {
                Validator.NotNull(value, nameof(this.C));
                this.c = value;
                this.FireOnPropertyChanged();
            }
        }
    }
}
