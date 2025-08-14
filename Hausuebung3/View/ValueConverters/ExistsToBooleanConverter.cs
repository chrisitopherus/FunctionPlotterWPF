//-----------------------------------------------------------------------
// <copyright file="ExistsToBooleanConverter.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the ExistsToBooleanConverter class which represents a converter between the existence of something and a boolean.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.View.ValueConverters
{
    using System;
    using System.Globalization;
    using System.Windows.Data;

    /// <summary>
    /// Defines the <see cref="ExistsToBooleanConverter" /> which represents a converter between the existence of something and a boolean.
    /// </summary>
    public class ExistsToBooleanConverter : IValueConverter
    {
        /// <summary>
        /// Converts <see cref="object"/> to <see cref="bool"/>.
        /// </summary>
        /// <param name="value">The value, expected to be <see cref="object"/>.</param>
        /// <param name="targetType">The target, expected to be <see cref="bool"/>.</param>
        /// <param name="parameter">Additional parameter, which is not used.</param>
        /// <param name="culture">The culture information, which is not used.</param>
        /// <returns>The converted <see cref="bool"/>.</returns>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value != null;
        }

        /// <summary>
        /// Converts <see cref="bool"/> back to <see cref="object"/>.
        /// </summary>
        /// <param name="value">The value, expected to be <see cref="bool"/>.</param>
        /// <param name="targetType">The target, expected to be <see cref="object"/>.</param>
        /// <param name="parameter">Additional parameter, which is not used.</param>
        /// <param name="culture">The culture information, which is not used.</param>
        /// <returns>The converted <see cref="object"/>.</returns>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return null;
        }
    }
}
