//-----------------------------------------------------------------------
// <copyright file="FunctionFactory.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the FunctionFactory class which represents a factory for functions.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.Helper.Function
{
    using System;
    using System.Collections.Generic;
    using Hausuebung3.Helper.Function.Factories;
    using Hausuebung3.Model.Functions;

    /// <summary>
    /// Defines the <see cref="FunctionFactory" /> which represents a factory for functions.
    /// </summary>
    public class FunctionFactory
    {
        /// <summary>
        /// Defines the storage for the registered factories.
        /// </summary>
        private Dictionary<int, IFunctionFactory> registeredFactories = new Dictionary<int, IFunctionFactory>();

        /// <summary>
        /// Initializes the factory for plot functions.
        /// </summary>
        /// <returns>The <see cref="FunctionFactory"/> for plot functions.</returns>
        public static FunctionFactory InitializeForPlot()
        {
            FunctionFactory functionFactory = new FunctionFactory();
            functionFactory.RegisterFactory(FunctionType.Polynomial, new PolynomialFunctionFactory());
            functionFactory.RegisterFactory(FunctionType.Sin, new SinusFunctionFactory());
            functionFactory.RegisterFactory(FunctionType.Cos, new CosinusFunctionFactory());
            functionFactory.RegisterFactory(FunctionType.Tan, new TangensFunctionFactory());
            return functionFactory;
        }

        /// <summary>
        /// Registers a factory.
        /// </summary>
        /// <param name="type">The type of the function.</param>
        /// <param name="factory">The factory for the type.</param>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the factory is null.
        /// </exception>
        public void RegisterFactory(FunctionType type, IFunctionFactory factory)
        {
            Validator.NotNull(factory, nameof(factory));
            this.registeredFactories.Add(Convert.ToInt32(type), factory);
        }

        /// <summary>
        /// Creates a <see cref="PlotFunction"/>.
        /// </summary>
        /// <param name="type">The type of the function.</param>
        /// <param name="name">The name of the function.</param>
        /// <param name="coefficients">The coefficients of the function.</param>
        /// <returns>The created <see cref="PlotFunction"/>.</returns>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the...
        /// ...name is null or
        /// ...the coefficients are null.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Is raised if no factory is registered for the specified type.
        /// </exception>
        public PlotFunction Create(int type, string name, IEnumerable<double> coefficients)
        {
            Validator.NotNull(name, nameof(name));
            Validator.NotNull(coefficients, nameof(coefficients));
            if (this.registeredFactories.TryGetValue(type, out var factory))
            {
                return factory.Create(name, coefficients);
            }
            else
            {
                throw new ArgumentOutOfRangeException(nameof(type), "No factory registered for the specified type.");
            }
        }

        /// <summary>
        /// Creates a <see cref="PlotFunction"/>.
        /// </summary>
        /// <param name="type">The type of the function.</param>
        /// <param name="name">The name of the function.</param>
        /// <returns>The created <see cref="PlotFunction"/>.</returns>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the name is null.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Is raised if no factory is registered for the specified type.
        /// </exception>
        public PlotFunction Create(FunctionType type, string name)
        {
            if (this.registeredFactories.TryGetValue(Convert.ToInt32(type), out var factory))
            {
                return factory.Create(name);
            }
            else
            {
                throw new ArgumentOutOfRangeException(nameof(type), "No factory registered for the specified type.");
            }
        }
    }
}
