//-----------------------------------------------------------------------
// <copyright file="PlotSettingsSerializer.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the PlotSettingsSerializer class which represents a serializer of plot settings.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.Helper.File.FPLOTSTATE
{
    using System;
    using System.Collections.Generic;
    using Hausuebung3.Helper.File.FPLOT;
    using Hausuebung3.Model.Settings;

    /// <summary>
    /// Defines the <see cref="PlotSettingsSerializer" /> which represents a serializer of plot settings.
    /// </summary>
    public class PlotSettingsSerializer
    {
        /// <summary>
        /// Defines the serializer for function configurations.
        /// </summary>
        private FunctionConfigurationSerializer functionSerializer = new FunctionConfigurationSerializer();

        /// <summary>
        /// Defines the serialization helper.
        /// </summary>
        private SerializeHelper helper = new SerializeHelper();

        /// <summary>
        /// Serializes <see cref="PlotSettings"/>.
        /// </summary>
        /// <param name="plotSettings">The <see cref="PlotSettings"/> to serialize.</param>
        /// <returns>The serialized <see cref="PlotSettings"/>.</returns>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the settings are null.
        /// </exception>
        public byte[] Serialize(PlotSettings plotSettings)
        {
            Validator.NotNull(plotSettings, nameof(plotSettings));
            var buffer = new List<byte>();
            buffer.AddRange(this.SerializeAxis(plotSettings.XAxis));
            buffer.AddRange(BitConverter.GetBytes('\n'));
            buffer.AddRange(this.SerializeAxis(plotSettings.YAxis));
            buffer.AddRange(BitConverter.GetBytes('\n'));
            buffer.AddRange(this.functionSerializer.Serialize(plotSettings.FunctionConfigs));
            return buffer.ToArray();
        }

        /// <summary>
        /// Serializes <see cref="AxisSettings"/>.
        /// </summary>
        /// <param name="axis">The <see cref="AxisSettings"/> to serialize.</param>
        /// <returns>The serialized <see cref="AxisSettings"/>.</returns>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the settings are null.
        /// </exception>
        private IEnumerable<byte> SerializeAxis(AxisSettings axis)
        {
            Validator.NotNull(axis, nameof(axis));
            var buffer = new List<byte>();
            buffer.AddRange(this.helper.SerializeRGBColor(axis.Color.Color));
            buffer.AddRange(BitConverter.GetBytes(axis.LowerLimit));
            buffer.AddRange(BitConverter.GetBytes(axis.UpperLimit));
            buffer.AddRange(BitConverter.GetBytes(axis.Visibility));
            buffer.AddRange(this.SerializeGrid(axis.Grid));
            return buffer;
        }

        /// <summary>
        /// Serializes <see cref="GridSettings"/>.
        /// </summary>
        /// <param name="grid">The <see cref="GridSettings"/> to serialize.</param>
        /// <returns>The serialized <see cref="GridSettings"/>.</returns>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the settings are null.
        /// </exception>
        private IEnumerable<byte> SerializeGrid(GridSettings grid)
        {
            Validator.NotNull(grid, nameof(grid));
            var buffer = new List<byte>();
            buffer.AddRange(this.helper.SerializeRGBColor(grid.Color.Color));
            buffer.AddRange(BitConverter.GetBytes(grid.Interval));
            buffer.AddRange(BitConverter.GetBytes(grid.LineWidth));
            buffer.AddRange(BitConverter.GetBytes(grid.Visibility));
            return buffer;
        }
    }
}
