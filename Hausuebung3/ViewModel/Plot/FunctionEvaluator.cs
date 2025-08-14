//-----------------------------------------------------------------------
// <copyright file="FunctionEvaluator.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the FunctionEvaluator class which represents an evaluator for the functions.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.ViewModel.Plot
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Hausuebung3.Helper;
    using Hausuebung3.Model.Functions;

    /// <summary>
    /// Defines the <see cref="FunctionEvaluator" /> which represents an evaluator for the functions.
    /// </summary>
    public class FunctionEvaluator
    {
        /// <summary>
        /// Calculates the function data for specified functions.
        /// </summary>
        /// <param name="functions">The function configurations.</param>
        /// <param name="min">The minimum x value.</param>
        /// <param name="max">The maximum x value.</param>
        /// <param name="width">The width of the view.</param>
        /// <returns>The evaluated function data.</returns>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the function configurations are null.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Is raised if the width is less than 0.
        /// </exception>
        public FunctionData[] CalculateFunctionValues(IEnumerable<FunctionConfiguration> functions, double min, double max, double width)
        {
            Validator.NotNull(functions, nameof(functions));
            Validator.NotLower(width, 0, nameof(width));
            var onlyVisibleFunctions = functions.Where(function => function.Visibility).ToArray();
            var results = new FunctionData[onlyVisibleFunctions.Length];
            if (onlyVisibleFunctions.Length == 0)
            {
                return results;
            }

            Parallel.For(
                0,
                results.Length,
                i =>
                {
                    var function = onlyVisibleFunctions[i];
                    var values = function.Function.GetValuesAt(min, max, width - 10);
                    results[i] = new FunctionData(values, function);
                });

            return results;
        }
    }
}
