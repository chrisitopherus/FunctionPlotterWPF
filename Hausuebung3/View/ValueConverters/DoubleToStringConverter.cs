//-----------------------------------------------------------------------
// <copyright file="DoubleToStringConverter.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the DoubleToStringConverter class which represents a converter between a double and a string.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.View.ValueConverters
{
    using System;
    using System.Globalization;
    using System.Windows.Data;

    /// <summary>
    /// Defines the <see cref="DoubleToStringConverter" /> which represents a converter between a double and a string.
    /// </summary>
    public class DoubleToStringConverter : IValueConverter
    {
        /// <summary>
        /// Converts <see cref="double"/> to <see cref="string"/>.
        /// </summary>
        /// <param name="value">The value, expected to be <see cref="double"/>.</param>
        /// <param name="targetType">The target, expected to be <see cref="string"/>.</param>
        /// <param name="parameter">Additional parameter, which is not used.</param>
        /// <param name="culture">The culture information, which is not used.</param>
        /// <returns>The converted <see cref="string"/>.</returns>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value.ToString();
        }

        /// <summary>
        /// Converts <see cref="string"/> back to <see cref="double"/>.
        /// </summary>
        /// <param name="value">The value, expected to be <see cref="string"/>.</param>
        /// <param name="targetType">The target, expected to be <see cref="double"/>.</param>
        /// <param name="parameter">Additional parameter, which is not used.</param>
        /// <param name="culture">The culture information, which is not used.</param>
        /// <returns>The converted <see cref="double"/>.</returns>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (double.TryParse(value.ToString(), out var result))
            {
                return result;
            }
            else
            {
                return 0;
            }
        }
    }
}
