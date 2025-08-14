//-----------------------------------------------------------------------
// <copyright file="SinusFunction.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the SinusFunction class which represents a sin function.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.Model.Functions.Trigonometric
{
    using System;

    /// <summary>
    /// Defines the <see cref="SinusFunction" /> which represents a sin function.
    /// </summary>
    public class SinusFunction : TrigonometricPlotFunction
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SinusFunction"/> class.
        /// </summary>
        /// <param name="name">The name of the function.</param>
        /// <param name="a">The a coefficient.</param>
        /// <param name="b">The b coefficient.</param>
        /// <param name="c">The c coefficient.</param>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the name is null.
        /// </exception>
        public SinusFunction(string name, double a, double b, double c)
            : base(name, FunctionType.Sin, a, b, c)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SinusFunction"/> class.
        /// </summary>
        /// <param name="name">The name of the function.</param>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the name is null.
        /// </exception>
        public SinusFunction(string name)
            : base(name, FunctionType.Sin)
        {
        }

        /// <summary>
        /// Creates the function signature.
        /// </summary>
        /// <returns>The signature.</returns>
        public override string CreateSignature()
        {
            return $"{this.A.Value} * sin({this.B.Value} * x) + {this.C.Value}";
        }

        /// <summary>
        /// Gets the bending of the function.
        /// </summary>
        /// <param name="x">The x position.</param>
        /// <returns>The bending value at <paramref name="x"/>.</returns>
        public override double GetBendingAt(double x)
        {
            return -this.A.Value * Math.Pow(this.B.Value, 2) * Math.Sin(this.B.Value * x);
        }

        /// <summary>
        /// Defines the function.
        /// </summary>
        /// <param name="x">The x position.</param>
        /// <returns>The function value at <paramref name="x"/>.</returns>
        protected override double Function(double x)
        {
            return (this.A.Value * Math.Sin(this.B.Value * x)) + this.C.Value;
        }
    }
}
