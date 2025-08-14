//-----------------------------------------------------------------------
// <copyright file="ColorHelper.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the static ColorHelper class which represents a helper for working with colors.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.Helper
{
    using System;
    using System.Windows.Media;

    /// <summary>
    /// Defines the static <see cref="ColorHelper" /> which represents a helper for working with colors.
    /// </summary>
    public static class ColorHelper
    {
        /// <summary>
        /// Defines the random instance.
        /// </summary>
        private static Random random = new Random();

        /// <summary>
        /// Generates a random solid color brush.
        /// </summary>
        /// <returns>The generated brush.</returns>
        public static SolidColorBrush GenerateRandomBrush()
        {
            byte red = Convert.ToByte(random.Next(256));
            byte green = Convert.ToByte(random.Next(256));
            byte blue = Convert.ToByte(random.Next(256));

            SolidColorBrush randomBrush = new SolidColorBrush(Color.FromRgb(red, green, blue));
            return randomBrush;
        }
    }
}
