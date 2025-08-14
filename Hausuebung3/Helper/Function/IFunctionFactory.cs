//-----------------------------------------------------------------------
// <copyright file="IFunctionFactory.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the IFunctionFactory interface which represents a factory for a function.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.Helper.Function
{
    using System.Collections.Generic;
    using Hausuebung3.Model.Functions;

    /// <summary>
    /// Defines the <see cref="IFunctionFactory" /> which represents a factory for a function.
    /// </summary>
    public interface IFunctionFactory
    {
        /// <summary>
        /// Creates the function.
        /// </summary>
        /// <param name="name">The name of the function.</param>
        /// <param name="coefficients">The coefficients of the function.</param>
        /// <returns>The created <see cref="PlotFunction"/>.</returns>
        PlotFunction Create(string name, IEnumerable<double> coefficients);

        /// <summary>
        /// Creates the function.
        /// </summary>
        /// <param name="name">The name of the function.</param>
        /// <returns>The created <see cref="PlotFunction"/>.</returns>
        PlotFunction Create(string name);
    }
}
