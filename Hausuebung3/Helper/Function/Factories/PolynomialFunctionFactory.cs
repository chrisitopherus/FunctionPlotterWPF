//-----------------------------------------------------------------------
// <copyright file="PolynomialFunctionFactory.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the PolynomialFunctionFactory class which represents a factory for a polynomial function.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.Helper.Function.Factories
{
    using System;
    using System.Collections.Generic;
    using Hausuebung3.Model.Functions;
    using Hausuebung3.Model.Functions.Polynomial;

    /// <summary>
    /// Defines the <see cref="PolynomialFunctionFactory" /> which represents a factory for a polynomial function.
    /// </summary>
    public class PolynomialFunctionFactory : IFunctionFactory
    {
        /// <summary>
        /// Defines the amount of coefficients.
        /// </summary>
        private readonly int amountOfCoefficients = 1;

        /// <summary>
        /// Creates the <see cref="PolynomialFunction"/>.
        /// </summary>
        /// <param name="name">The name of the function.</param>
        /// <param name="coefficients">The coefficients of the function.</param>
        /// <returns>The created <see cref="PlotFunction"/>.</returns>
        /// <exception cref="ArgumentNullException">
        /// Is raised if...
        /// ...the name is null or
        /// ...the coefficients are null.
        /// </exception>
        public PlotFunction Create(string name, IEnumerable<double> coefficients)
        {
            Validator.NotNull(name, nameof(name));
            Validator.NotNull(coefficients, nameof(coefficients));
            return new PolynomialFunction(name, coefficients);
        }

        /// <summary>
        /// Creates a <see cref="PolynomialFunction"/>.
        /// </summary>
        /// <param name="name">The name of the function.</param>
        /// <returns>The created <see cref="PlotFunction"/>.</returns>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the name is null.
        /// </exception>
        public PlotFunction Create(string name)
        {
            Validator.NotNull(name, nameof(name));
            return this.Create(name, new double[this.amountOfCoefficients]);
        }
    }
}
