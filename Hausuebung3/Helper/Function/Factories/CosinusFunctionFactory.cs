//-----------------------------------------------------------------------
// <copyright file="CosinusFunctionFactory.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the CosinusFunctionFactory class which represents a factory for a cosinus function.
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
    /// Defines the <see cref="CosinusFunctionFactory" /> which represents a factory for a cos function.
    /// </summary>
    public class CosinusFunctionFactory : IFunctionFactory
    {
        /// <summary>
        /// Defines the amount of coefficients.
        /// </summary>
        private readonly int amountOfCoefficients = 3;

        /// <summary>
        /// Creates the <see cref="CosinusFunction"/>.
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

            return new CosinusFunction(
                name,
                coefficients.ElementAt(0),
                coefficients.ElementAt(1),
                coefficients.ElementAt(2));
        }

        /// <summary>
        /// Creates a <see cref="CosinusFunction"/>.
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
