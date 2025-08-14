//-----------------------------------------------------------------------
// <copyright file="PlotController.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the PlotController class which represents a controller for the plot.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.ViewModel.Plot
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Hausuebung3.Helper;
    using Hausuebung3.Model.Functions;
    using Hausuebung3.Model.Settings;

    /// <summary>
    /// Defines the <see cref="PlotController" /> which represents a controller for the plot.
    /// </summary>
    public class PlotController
    {
        /// <summary>
        /// Adjust the plot settings.
        /// </summary>
        /// <param name="settings">The settings.</param>
        /// <param name="functionValues">The function values.</param>
        /// <exception cref="ArgumentNullException">
        /// Is raised if...
        /// ...the settings are null or
        /// ...the function values are null.
        /// </exception>
        public void Adjust(PlotSettings settings, IEnumerable<FunctionData> functionValues)
        {
            Validator.NotNull(settings, nameof(settings));
            Validator.NotNull(functionValues, nameof(functionValues));
            settings.YAxis = this.ScaleYAxis(settings.YAxis, functionValues);
        }

        /// <summary>
        /// Scales the y axis to fit all values.
        /// </summary>
        /// <param name="axis">The axis settings.</param>
        /// <param name="functionValues">The function values.</param>
        /// <returns>The adjusted axis settings.</returns>
        /// <exception cref="ArgumentNullException">
        /// Is raised if...
        /// ...the axis is null or
        /// ...the function values are null.
        /// </exception>
        private AxisSettings ScaleYAxis(AxisSettings axis, IEnumerable<FunctionData> functionValues)
        {
            Validator.NotNull(axis, nameof(axis));
            Validator.NotNull(functionValues, nameof(functionValues));
            if (functionValues.Count() == 0)
            {
                axis.LowerLimit = -3;
                axis.UpperLimit = 3;
            }
            else
            {
                axis.LowerLimit = functionValues.Min(data => data.Values.Min(point => point.Y));
                axis.UpperLimit = functionValues.Max(data => data.Values.Max(point => point.Y));
                if (axis.LowerLimit == 0 && axis.UpperLimit == 0)
                {
                    axis.LowerLimit = -1;
                    axis.UpperLimit = 1;
                }
            }

            return axis;
        }
    }
}
