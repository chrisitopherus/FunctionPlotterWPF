//-----------------------------------------------------------------------
// <copyright file="SerializeHelper.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the SerializeHelper class which represents a helper for serialization.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.Helper.File
{
    using System;
    using System.Linq;
    using System.Text;
    using System.Windows.Media;

    /// <summary>
    /// Defines the <see cref="SerializeHelper" /> which represents a helper for serialization.
    /// </summary>
    public class SerializeHelper
    {
        /// <summary>
        /// Creates a length prefixed string.
        /// </summary>
        /// <param name="value">The value to prefix.</param>
        /// <returns>The length prefixed value.</returns>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the value is null.
        /// </exception>
        public byte[] CreateLengthPrefixedString(string value)
        {
            Validator.NotNull(nameof(value), value);
            byte[] bytesOfValue = Encoding.UTF8.GetBytes(value);
            byte[] lengthBytes = BitConverter.GetBytes(bytesOfValue.Length);
            return lengthBytes.Concat(bytesOfValue).ToArray();
        }

        /// <summary>
        /// Serializes a RGB color.
        /// </summary>
        /// <param name="color">The color to serialize.</param>
        /// <returns>The serialized color.</returns>
        public byte[] SerializeRGBColor(Color color)
        {
            return new byte[] { color.R, color.G, color.B };
        }
    }
}
