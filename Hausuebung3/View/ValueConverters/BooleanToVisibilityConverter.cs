//-----------------------------------------------------------------------
// <copyright file="BooleanToVisibilityConverter.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the BooleanToVisibilityConverter class which represents a converter between a boolean and the visibility.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.View.ValueConverters
{
    using System;
    using System.Globalization;
    using System.Windows;
    using System.Windows.Data;

    /// <summary>
    /// Defines the <see cref="BooleanToVisibilityConverter" /> which represents a converter between a boolean and the visibility.
    /// </summary>
    public class BooleanToVisibilityConverter : IValueConverter
    {
        /// <summary>
        /// Converts <see cref="bool"/> to <see cref="Visibility"/>.
        /// </summary>
        /// <param name="value">The value, expected to be <see cref="bool"/>.</param>
        /// <param name="targetType">The target, expected to be <see cref="Visibility"/>.</param>
        /// <param name="parameter">Additional parameter, which is not used.</param>
        /// <param name="culture">The culture information, which is not used.</param>
        /// <returns>The converted visibility.</returns>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool visible = (bool)value;
            if (visible)
            {
                return Visibility.Visible;
            }

            return Visibility.Collapsed;
        }

        /// <summary>
        /// Converts <see cref="Visibility"/> back to <see cref="bool"/>.
        /// </summary>
        /// <param name="value">The value, expected to be <see cref="Visibility"/>.</param>
        /// <param name="targetType">The target type, expected to be <see cref="bool"/>.</param>
        /// <param name="parameter">The additional parameter, which are not used.</param>
        /// <param name="culture">The culture information, which are not used.</param>
        /// <returns>The <see cref="object"/>.</returns>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return null;
        }
    }
}
