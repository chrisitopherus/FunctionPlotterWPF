//-----------------------------------------------------------------------
// <copyright file="FunctionConfigurationSerializer.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the FunctionConfigurationSerializer class which represents a serializer of FunctionConfiguration.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.Helper.File.FPLOT
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Hausuebung3.Model.Functions;

    /// <summary>
    /// Defines the <see cref="FunctionConfigurationSerializer" /> which represents a serializer of <see cref="FunctionConfiguration"/>.
    /// </summary>
    public class FunctionConfigurationSerializer
    {
        /// <summary>
        /// Defines the serialization helper.
        /// </summary>
        private SerializeHelper helper = new SerializeHelper();

        /// <summary>
        /// Serializes specified function configurations.
        /// </summary>
        /// <param name="configs">The function configurations.</param>
        /// <returns>The serialized function configurations.</returns>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the configurations are null.
        /// </exception>
        public byte[] Serialize(IEnumerable<FunctionConfiguration> configs)
        {
            Validator.NotNull(configs, nameof(configs));
            var buffer = new List<byte>();
            buffer.AddRange(BitConverter.GetBytes(configs.Count()));
            buffer.AddRange(BitConverter.GetBytes('\n'));
            foreach (var config in configs)
            {
                buffer.AddRange(this.SerializeFunctionConfiguration(config));
            }

            return buffer.ToArray();
        }

        /// <summary>
        /// Serializes a single <see cref="FunctionConfiguration"/>.
        /// </summary>
        /// <param name="config">The function configuration.</param>
        /// <returns>The serialized <see cref="FunctionConfiguration"/>.</returns>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the config are null.
        /// </exception>
        private byte[] SerializeFunctionConfiguration(FunctionConfiguration config)
        {
            Validator.NotNull(config, nameof(config));
            var buffer = new List<byte>();
            buffer.AddRange(this.helper.SerializeRGBColor(config.Color.Color));
            buffer.AddRange(BitConverter.GetBytes(config.LineWidth));
            buffer.AddRange(BitConverter.GetBytes(config.Visibility));
            buffer.AddRange(BitConverter.GetBytes(Convert.ToInt32(config.Function.Type)));
            buffer.AddRange(this.helper.CreateLengthPrefixedString(config.Function.Name));
            buffer.AddRange(BitConverter.GetBytes(config.Function.Parameters.Count()));
            foreach (var param in config.Function.Parameters)
            {
                buffer.AddRange(BitConverter.GetBytes(param.Value));
            }

            return buffer.ToArray();
        }
    }
}
