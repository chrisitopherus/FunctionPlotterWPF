//-----------------------------------------------------------------------
// <copyright file="VisibilityToBooleanConverter.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the VisibilityToBooleanConverter class which represents a converter between visibility and a boolean.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.View.ValueConverters
{
    using System;
    using System.Globalization;
    using System.Windows;
    using System.Windows.Data;

    /// <summary>
    /// Defines the <see cref="VisibilityToBooleanConverter" /> which represents a converter between <see cref="Visibility"/> and <see cref="bool"/>.
    /// </summary>
    public class VisibilityToBooleanConverter : IValueConverter
    {
        /// <summary>
        /// Converts <see cref="Visibility"/> to <see cref="bool"/>.
        /// </summary>
        /// <param name="value">The value, expected to be <see cref="Visibility"/>.</param>
        /// <param name="targetType">The target, expected to be <see cref="bool"/>.</param>
        /// <param name="parameter">Additional parameter, which is not used.</param>
        /// <param name="culture">The culture information, which is not used.</param>
        /// <returns>The converted <see cref="bool"/>.</returns>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var visibility = (Visibility)value;
            if (visibility == Visibility.Visible)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// Converts <see cref="bool"/> back to <see cref="Visibility"/>.
        /// </summary>
        /// <param name="value">The value, expected to be <see cref="bool"/>.</param>
        /// <param name="targetType">The target, expected to be <see cref="Visibility"/>.</param>
        /// <param name="parameter">Additional parameter, which is not used.</param>
        /// <param name="culture">The culture information, which is not used.</param>
        /// <returns>The converted <see cref="Visibility"/>.</returns>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (bool)value ? Visibility.Visible : Visibility.Collapsed;
        }
    }
}
