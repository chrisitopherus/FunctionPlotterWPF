//-----------------------------------------------------------------------
// <copyright file="PolynomialFunction.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the PolynomialFunction class which represents a polynomial function.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.Model.Functions.Polynomial
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    /// <summary>
    /// Defines the <see cref="PolynomialFunction" /> which represents a polynomial function.
    /// </summary>
    public class PolynomialFunction : PlotFunction
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PolynomialFunction"/> class.
        /// </summary>
        /// <param name="name">The name of the function.</param>
        /// <param name="coefficients">The coefficients of the function.</param>
        /// <exception cref="ArgumentNullException">
        /// Is raised if...
        /// ...the name is null or
        /// ...the coefficients are null.
        /// </exception>
        public PolynomialFunction(string name, IEnumerable<double> coefficients)
            : base(name, FunctionType.Polynomial, coefficients.Select((c, i) => new FunctionParameter($"a{i}", c)).ToArray())
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PolynomialFunction"/> class.
        /// </summary>
        /// <param name="name">The name of the function.</param>
        /// <param name="degree">The degree of the function.</param>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the name is null.
        /// </exception>
        public PolynomialFunction(string name, int degree)
            : base(name, FunctionType.Polynomial)
        {
            degree += 1;
            for (int i = 0; i < degree; i++)
            {
                this.Parameters.Add(new FunctionParameter($"a{i}"));
            }
        }

        /// <summary>
        /// Gets the bending of the function.
        /// </summary>
        /// <param name="x">The x position.</param>
        /// <returns>The bending value at <paramref name="x"/>.</returns>
        public override double GetBendingAt(double x)
        {
            double secondDerivativeValue = 0;
            foreach (var (coefficient, power) in this.Parameters.Select((c, i) => (c.Value, i)))
            {
                if (power >= 2)
                {
                    secondDerivativeValue += coefficient * power * (power - 1) * Math.Pow(x, power - 2);
                }
            }

            return secondDerivativeValue;
        }

        /// <summary>
        /// Creates the function signature.
        /// </summary>
        /// <returns>The signature.</returns>
        public override string CreateSignature()
        {
            var builder = new StringBuilder();
            foreach (var (coefficient, power) in this.Parameters.Select((c, i) => (c.Value, i)).Reverse())
            {
                if (!this.IsZero(coefficient))
                {
                    builder.Append($"{coefficient} * x^{power} + ");
                }
            }

            if (builder.Length == 0)
            {
                return "0";
            }

            builder.Remove(builder.Length - 2, 2);
            return builder.ToString();
        }

        /// <summary>
        /// Defines the function.
        /// </summary>
        /// <param name="x">The x position.</param>
        /// <returns>The function value at <paramref name="x"/>.</returns>
        protected override double Function(double x)
        {
            double value = 0;
            foreach (var (coefficient, power) in this.Parameters.Select((c, i) => (c.Value, i)))
            {
                value += coefficient * Math.Pow(x, power);
            }

            return value;
        }

        /// <summary>
        /// Checks if a value is 0.
        /// </summary>
        /// <param name="value">The value to check.</param>
        /// <returns>Whether the value is 0.</returns>
        private bool IsZero(double value)
        {
            return value == 0;
        }
    }
}
