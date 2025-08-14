//-----------------------------------------------------------------------
// <copyright file="FunctionConfigurationDeserializer.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the FunctionConfigurationDeserializer class which represents a deserializer of FunctionConfiguration.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.Helper.File.FPLOT
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Windows.Media;
    using Hausuebung3.Model.Functions;

    /// <summary>
    /// Defines the <see cref="FunctionConfigurationDeserializer" /> which represents a something that deserializes <see cref="FunctionConfiguration"/>.
    /// </summary>
    public class FunctionConfigurationDeserializer
    {
        /// <summary>
        /// Defines the deserialization helper.
        /// </summary>
        private DeserializeHelper helper = new DeserializeHelper();

        /// <summary>
        /// Deserializes from a buffer.
        /// </summary>
        /// <param name="buffer">The buffer containing the data.</param>
        /// <param name="processedBytes">The amount of already processed bytes of the buffer.</param>
        /// <returns>The deserialized function configurations.</returns>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the buffer is null.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Is raised if the processed bytes are less than 0.
        /// </exception>
        public IEnumerable<FunctionConfiguration> DeserializeFromBuffer(byte[] buffer, ref int processedBytes)
        {
            Validator.NotLower(processedBytes, 0, nameof(processedBytes));
            Validator.NotNull(buffer, nameof(buffer));
            int functionCount = BitConverter.ToInt32(buffer, processedBytes);
            processedBytes += 4;
            var functions = new FunctionConfiguration[functionCount];

            // skip linebreak
            processedBytes += 2;
            for (int i = 0; i < functionCount; i++)
            {
                functions[i] = this.DeserializeFunctionConfig(buffer, ref processedBytes);
            }

            return functions;
        }

        /// <summary>
        /// Deserializes from a buffer.
        /// </summary>
        /// <param name="buffer">The buffer containing the data.</param>
        /// <returns>The deserialized function configurations.</returns>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the buffer is null.
        /// </exception>
        public IEnumerable<FunctionConfiguration> DeserializeFromBuffer(byte[] buffer)
        {
            Validator.NotNull(buffer, nameof(buffer));
            int processedBytes = 0;
            int functionCount = BitConverter.ToInt32(buffer, 0);
            processedBytes += 4;
            var functions = new FunctionConfiguration[functionCount];

            // skip linebreak
            processedBytes += 2;
            for (int i = 0; i < functionCount; i++)
            {
                functions[i] = this.DeserializeFunctionConfig(buffer, ref processedBytes);
            }

            return functions;
        }

        /// <summary>
        /// Deserializes from a file.
        /// </summary>
        /// <param name="path">The path to the file.</param>
        /// <returns>The deserialized function configurations.</returns>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the path is null.
        /// </exception>
        public IEnumerable<FunctionConfiguration> DeserializeFromFile(string path)
        {
            Validator.NotNull(path, nameof(path));
            byte[] buffer = this.ReadFile(path);
            return this.DeserializeFromBuffer(buffer);
        }

        /// <summary>
        /// Reads a specified file.
        /// </summary>
        /// <param name="path">The path to the file.</param>
        /// <returns>The buffer of the file.</returns>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the path is null.
        /// </exception>
        private byte[] ReadFile(string path)
        {
            Validator.NotNull(path, nameof(path));
            var file = new FileInfo(path);
            using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.None))
            {
                var buffer = new byte[file.Length];
                fs.Read(buffer, 0, buffer.Length);
                return buffer;
            }
        }

        /// <summary>
        /// Deserializes a single function configuration.
        /// </summary>
        /// <param name="buffer">The buffer with the data.</param>
        /// <param name="processedBytes">The amount of processed bytes of the buffer.</param>
        /// <returns>The deserialized <see cref="FunctionConfiguration"/>.</returns>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the buffer is null.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Is raised if the processed bytes are less than 0.
        /// </exception>
        private FunctionConfiguration DeserializeFunctionConfig(byte[] buffer, ref int processedBytes)
        {
            Validator.NotNull(buffer, nameof(buffer));
            SolidColorBrush color = new SolidColorBrush(this.helper.DeserializeColor(buffer, ref processedBytes));
            double lineWidth = BitConverter.ToDouble(buffer, processedBytes);
            processedBytes += 8;
            bool visibility = BitConverter.ToBoolean(buffer, processedBytes);
            processedBytes++;
            var function = this.helper.DeserializeFunction(buffer, ref processedBytes);
            return new FunctionConfiguration(function)
            {
                Color = color,
                LineWidth = lineWidth,
                Visibility = visibility
            };
        }
    }
}
