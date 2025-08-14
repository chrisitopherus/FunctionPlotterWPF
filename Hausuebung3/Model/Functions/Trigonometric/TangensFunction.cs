//-----------------------------------------------------------------------
// <copyright file="TangensFunction.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the TangensFunction class which represents a tan function.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.Model.Functions.Trigonometric
{
    using System;

    /// <summary>
    /// Defines the <see cref="TangensFunction" /> which represents a tan function.
    /// </summary>
    public class TangensFunction : TrigonometricPlotFunction
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TangensFunction"/> class.
        /// </summary>
        /// <param name="name">The name of the function.</param>
        /// <param name="a">The a coefficient.</param>
        /// <param name="b">The b coefficient.</param>
        /// <param name="c">The c coefficient.</param>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the name is null.
        /// </exception>
        public TangensFunction(string name, double a, double b, double c)
            : base(name, FunctionType.Tan, a, b, c)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TangensFunction"/> class.
        /// </summary>
        /// <param name="name">The name of the function.</param>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the name is null.
        /// </exception>
        public TangensFunction(string name)
            : base(name, FunctionType.Tan)
        {
        }

        /// <summary>
        /// Creates the function signature.
        /// </summary>
        /// <returns>The signature.</returns>
        public override string CreateSignature()
        {
            return $"{this.A.Value} * tan({this.B.Value} * x) + {this.C.Value}";
        }

        /// <summary>
        /// Gets the bending of the function.
        /// </summary>
        /// <param name="x">The x position.</param>
        /// <returns>The bending value at <paramref name="x"/>.</returns>
        public override double GetBendingAt(double x)
        {
            return 2 * this.A.Value * Math.Pow(this.B.Value, 2) * this.Sec2(this.B.Value * x) * Math.Tan(this.B.Value * x);
        }

        /// <summary>
        /// Defines the function.
        /// </summary>
        /// <param name="x">The x position.</param>
        /// <returns>The function value at <paramref name="x"/>.</returns>
        protected override double Function(double x)
        {
            return (this.A.Value * Math.Tan(this.B.Value * x)) + this.C.Value;
        }

        /// <summary>
        /// Gets the secant to the power 2.
        /// </summary>
        /// <param name="x">The x position.</param>
        /// <returns>The secant to the power 2 at <paramref name="x"/>.</returns>
        private double Sec2(double x)
        {
            double secant = 1 / Math.Cos(x);
            return secant * secant;
        }
    }
}
