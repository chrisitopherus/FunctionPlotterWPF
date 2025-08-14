//-----------------------------------------------------------------------
// <copyright file="OppositeBooleanConverter.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the OppositeBooleanConverter class which represents a converter which converts boolean to its opposite value.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.View.ValueConverters
{
    using System;
    using System.Globalization;
    using System.Windows.Data;

    /// <summary>
    /// Defines the <see cref="OppositeBooleanConverter" /> which represents a converter which converts boolean to its opposite value.
    /// </summary>
    public class OppositeBooleanConverter : IValueConverter
    {
        /// <summary>
        /// Converts <see cref="bool"/> to its opposite <see cref="bool"/>.
        /// </summary>
        /// <param name="value">The value, expected to be <see cref="bool"/>.</param>
        /// <param name="targetType">The target, expected to be <see cref="bool"/>.</param>
        /// <param name="parameter">Additional parameter, which is not used.</param>
        /// <param name="culture">The culture information, which is not used.</param>
        /// <returns>The converted <see cref="bool"/>.</returns>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool convertedValue = (bool)value;
            if (convertedValue)
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Converts <see cref="bool"/> back to its opposite <see cref="bool"/>.
        /// </summary>
        /// <param name="value">The value, expected to be <see cref="bool"/>.</param>
        /// <param name="targetType">The target, expected to be <see cref="bool"/>.</param>
        /// <param name="parameter">Additional parameter, which is not used.</param>
        /// <param name="culture">The culture information, which is not used.</param>
        /// <returns>The converted <see cref="bool"/>.</returns>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return this.Convert(value, targetType, parameter, culture);
        }
    }
}
