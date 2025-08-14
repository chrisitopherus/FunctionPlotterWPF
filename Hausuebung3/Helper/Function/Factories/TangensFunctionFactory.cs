//-----------------------------------------------------------------------
// <copyright file="TangensFunctionFactory.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the TangensFunctionFactory class which represents a factory for a tangens function.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.Helper.Function.Factories
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Hausuebung3.Model.Functions;
    using Hausuebung3.Model.Functions.Trigonometric;

    /// <summary>
    /// Defines the <see cref="TangensFunctionFactory" /> which represents a factory for a tan function.
    /// </summary>
    public class TangensFunctionFactory : IFunctionFactory
    {
        /// <summary>
        /// Defines the amountOfCoefficients.
        /// </summary>
        private readonly int amountOfCoefficients = 3;

        /// <summary>
        /// Creates the <see cref="TangensFunction"/>.
        /// </summary>
        /// <param name="name">The name of the function.</param>
        /// <param name="coefficients">The coefficients of the function.</param>
        /// <returns>The created <see cref="PlotFunction"/>.</returns>
        /// <exception cref="ArgumentNullException">
        /// Is raised if...
        /// ...the name is null or
        /// ...the coefficients are null.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Is raised if the amount of coefficients is not 3.
        /// </exception>
        public PlotFunction Create(string name, IEnumerable<double> coefficients)
        {
            Validator.NotNull(name, nameof(name));
            Validator.NotNull(coefficients, nameof(coefficients));
            if (coefficients.Count() != 3)
            {
                throw new ArgumentOutOfRangeException(nameof(coefficients), "The specified value must contain 3 items.");
            }

            return new TangensFunction(
                name,
                coefficients.ElementAt(0),
                coefficients.ElementAt(1),
                coefficients.ElementAt(2));
        }

        /// <summary>
        /// Creates a <see cref="TangensFunction"/>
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
