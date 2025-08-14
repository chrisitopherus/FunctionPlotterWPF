//-----------------------------------------------------------------------
// <copyright file="PlotSettingsDeserializer.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the PlotSettingsDeserializer class which represents a serializer of the plot settings.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.Helper.File.FPLOTSTATE
{
    using System;
    using System.Windows.Media;
    using Hausuebung3.Helper.File.FPLOT;
    using Hausuebung3.Model.Settings;
    using Hausuebung3.Service;

    /// <summary>
    /// Defines the <see cref="PlotSettingsDeserializer" /> which represents a serializer of <see cref="PlotSettings"/>.
    /// </summary>
    public class PlotSettingsDeserializer
    {
        /// <summary>
        /// Defines the deserialization helper.
        /// </summary>
        private DeserializeHelper helper = new DeserializeHelper();

        /// <summary>
        /// Defines the file service.
        /// </summary>
        private IFileService fileService = new FileService();

        /// <summary>
        /// Defines the something that serializes function configuration.
        /// </summary>
        private FunctionConfigurationDeserializer functionDeserializer = new FunctionConfigurationDeserializer();

        /// <summary>
        /// Deserialize from a buffer.
        /// </summary>
        /// <param name="buffer">The buffer containing the data.</param>
        /// <returns>The deserialized <see cref="PlotSettings"/>.</returns>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the buffer is null.
        /// </exception>
        public PlotSettings DeserializeFromBuffer(byte[] buffer)
        {
            Validator.NotNull(buffer, nameof(buffer));
            int processedBytes = 0;
            var xAxis = this.DeserializeAxisSettings(buffer, ref processedBytes);

            // skip linebreak
            processedBytes += 2;
            var yAxis = this.DeserializeAxisSettings(buffer, ref processedBytes);

            // skip linebreak
            processedBytes += 2;
            var functionConfigs = this.functionDeserializer.DeserializeFromBuffer(buffer, ref processedBytes);
            return new PlotSettings(xAxis, yAxis, functionConfigs);
        }

        /// <summary>
        /// Deserialize from a file.
        /// </summary>
        /// <param name="path">The path of the file.</param>
        /// <returns>The deserialized <see cref="PlotSettings"/>.</returns>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the path is null.
        /// </exception>
        public PlotSettings DeserializeFromFile(string path)
        {
            Validator.NotNull(path, nameof(path));
            byte[] buffer = this.fileService.Read(path);
            return this.DeserializeFromBuffer(buffer);
        }

        /// <summary>
        /// Deserializes axis settings.
        /// </summary>
        /// <param name="buffer">The buffer containing the axis settings.</param>
        /// <param name="processedBytes">The amount of processed bytes of the buffer.</param>
        /// <returns>The deserialized <see cref="AxisSettings"/>.</returns>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the buffer is null.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Is raised if the processed bytes are less than 0.
        /// </exception>
        private AxisSettings DeserializeAxisSettings(byte[] buffer, ref int processedBytes)
        {
            Validator.NotNull(buffer, nameof(buffer));
            Validator.NotLower(processedBytes, 0, nameof(processedBytes));
            SolidColorBrush color = new SolidColorBrush(this.helper.DeserializeColor(buffer, ref processedBytes));
            double lowerLimit = BitConverter.ToDouble(buffer, processedBytes);
            processedBytes += 8;
            double upperLimit = BitConverter.ToDouble(buffer, processedBytes);
            processedBytes += 8;
            bool visible = BitConverter.ToBoolean(buffer, processedBytes);
            processedBytes += 1;
            GridSettings grid = this.DeserializeGridSettings(buffer, ref processedBytes);
            return new AxisSettings(color, lowerLimit, upperLimit, visible, grid);
        }

        /// <summary>
        /// Deserializes grid settings.
        /// </summary>
        /// <param name="buffer">The buffer containing the grid settings.</param>
        /// <param name="processedBytes">The amount of processed bytes of the buffer.</param>
        /// <returns>The deserialized <see cref="GridSettings"/>.</returns>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the buffer is null.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Is raised if the processed bytes are less than 0.
        /// </exception>
        private GridSettings DeserializeGridSettings(byte[] buffer, ref int processedBytes)
        {
            Validator.NotNull(buffer, nameof(buffer));
            Validator.NotLower(processedBytes, 0, nameof(processedBytes));
            SolidColorBrush color = new SolidColorBrush(this.helper.DeserializeColor(buffer, ref processedBytes));
            double interval = BitConverter.ToDouble(buffer, processedBytes);
            processedBytes += 8;
            double lineWidth = BitConverter.ToDouble(buffer, processedBytes);
            processedBytes += 8;
            bool visible = BitConverter.ToBoolean(buffer, processedBytes);
            processedBytes += 1;
            return new GridSettings(color, interval, lineWidth, visible);
        }
    }
}
