//-----------------------------------------------------------------------
// <copyright file="ExistsToVisibilityConverter.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the ExistsToVisibilityConverter class which represents a converter between the existence of something and visibility.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.View.ValueConverters
{
    using System;
    using System.Globalization;
    using System.Windows;
    using System.Windows.Data;

    /// <summary>
    /// Defines the <see cref="ExistsToVisibilityConverter" /> which represents a converter between the existence of something and <see cref="Visibility"/>.
    /// </summary>
    public class ExistsToVisibilityConverter : IValueConverter
    {
        /// <summary>
        /// Converts <see cref="object"/> to <see cref="Visibility"/>.
        /// </summary>
        /// <param name="value">The value, expected to be <see cref="object"/>.</param>
        /// <param name="targetType">The target, expected to be <see cref="Visibility"/>.</param>
        /// <param name="parameter">Additional parameter, which is not used.</param>
        /// <param name="culture">The culture information, which is not used.</param>
        /// <returns>The converted <see cref="Visibility"/>.</returns>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool exists = value != null;
            if (exists)
            {
                return Visibility.Visible;
            }

            return Visibility.Collapsed;
        }

        /// <summary>
        /// Converts <see cref="Visibility"/> back to <see cref="object"/>.
        /// </summary>
        /// <param name="value">The value, expected to be <see cref="Visibility"/>.</param>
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
