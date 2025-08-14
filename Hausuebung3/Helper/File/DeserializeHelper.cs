//-----------------------------------------------------------------------
// <copyright file="DeserializeHelper.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the DeserializeHelper class which represents a helper for deserialization.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.Helper.File
{
    using System;
    using System.Text;
    using System.Windows.Media;
    using Hausuebung3.Helper.Function;
    using Hausuebung3.Model.Functions;

    /// <summary>
    /// Defines the <see cref="DeserializeHelper" /> which represents a helper for deserialization.
    /// </summary>
    public class DeserializeHelper
    {
        /// <summary>
        /// Defines the function factory.
        /// </summary>
        private FunctionFactory functionFactory = FunctionFactory.InitializeForPlot();

        /// <summary>
        /// Reads a length prefixed string from a buffer.
        /// </summary>
        /// <param name="buffer">The buffer containing the string.</param>
        /// <param name="processedBytes">The amount of processed bytes of the buffer.</param>
        /// <returns>The deserialized <see cref="string"/>.</returns>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the buffer is null.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Is raised if the processed bytes are less than 0.
        /// </exception>
        public string ReadLengthPrefixedString(byte[] buffer, ref int processedBytes)
        {
            Validator.NotNull(buffer, nameof(buffer));
            Validator.NotLower(processedBytes, 0, nameof(processedBytes));
            int length = BitConverter.ToInt32(buffer, processedBytes);
            processedBytes += 4;
            string text = Encoding.UTF8.GetString(buffer, processedBytes, length);
            processedBytes += length;
            return text;
        }

        /// <summary>
        /// Deserializes a color from a buffer.
        /// </summary>
        /// <param name="buffer">The buffer containing the color.</param>
        /// <param name="processedBytes">The amount of processed bytes of the buffer.</param>
        /// <returns>The deserialized <see cref="Color"/>.</returns>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the buffer is null.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Is raised if the processed bytes are less than 0.
        /// </exception>
        public Color DeserializeColor(byte[] buffer, ref int processedBytes)
        {
            Validator.NotNull(buffer, nameof(buffer));
            Validator.NotLower(processedBytes, 0, nameof(processedBytes));
            Color color = Color.FromRgb(buffer[processedBytes], buffer[processedBytes + 1], buffer[processedBytes + 2]);
            processedBytes += 3;
            return color;
        }

        /// <summary>
        /// Deserializes a function.
        /// </summary>
        /// <param name="buffer">The buffer containing the function.</param>
        /// <param name="processedBytes">The amount of processed bytes of the buffer.</param>
        /// <returns>The deserialized <see cref="PlotFunction"/>.</returns>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the buffer is null.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Is raised if the processed bytes are less than 0.
        /// </exception>
        public PlotFunction DeserializeFunction(byte[] buffer, ref int processedBytes)
        {
            Validator.NotNull(buffer, nameof(buffer));
            Validator.NotLower(processedBytes, 0, nameof(processedBytes));
            int type = BitConverter.ToInt32(buffer, processedBytes);
            processedBytes += 4;
            string name = this.ReadLengthPrefixedString(buffer, ref processedBytes);
            int parameterCount = BitConverter.ToInt32(buffer, processedBytes);
            processedBytes += 4;
            double[] parameters = new double[parameterCount];
            for (int i = 0; i < parameters.Length; i++)
            {
                parameters[i] = BitConverter.ToDouble(buffer, processedBytes);
                processedBytes += 8;
            }

            return this.functionFactory.Create(type, name, parameters);
        }
    }
}
