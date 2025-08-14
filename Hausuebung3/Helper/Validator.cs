//-----------------------------------------------------------------------
// <copyright file="Validator.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the static Validator class which represents a utility to make assumptions about objects.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.Helper
{
    using System;

    /// <summary>
    /// Defines the static <see cref="Validator" /> which represents a utility to make assumptions about objects.
    /// </summary>
    public static class Validator
    {
        /// <summary>
        /// Assumes that <paramref name="paramValue"/> is not null.
        /// Otherwise it will throw an <see cref="ArgumentNullException"/>.
        /// </summary>
        /// <typeparam name="TNullable">Any value that could be null.</typeparam>
        /// <param name="paramValue">Object to be assumed not null.</param>
        /// <param name="paramName">The parameter name to be reported in the <see cref="ArgumentNullException"/>.</param>
        public static void NotNull<TNullable>(TNullable paramValue, string paramName)
            where TNullable : class
        {
            if (paramValue == null)
            {
                throw new ArgumentNullException(paramName, "The specified value must not be null.");
            }
        }

        /// <summary>
        /// Assumes that <paramref name="paramValue"/> is not lower than <paramref name="min"/>.
        /// Otherwise it will throw an <see cref="ArgumentOutOfRangeException"/>.
        /// </summary>
        /// <typeparam name="TComparable">Any comparable value.</typeparam>
        /// <param name="paramValue">Object to be assumed not lower than <paramref name="min"/>.</param>
        /// <param name="min">Specifies the minimum value (included) of <paramref name="paramValue"/>.</param>
        /// <param name="paramName">The parameter name to be reported in the <see cref="ArgumentNullException"/>.</param>
        public static void NotLower<TComparable>(TComparable paramValue, TComparable min, string paramName)
            where TComparable : IComparable
        {
            if (paramValue.CompareTo(min) < 0)
            {
                throw new ArgumentOutOfRangeException(paramName, $"The specified value must not be less than {min}.");
            }
        }

        /// <summary>
        /// Assumes that <paramref name="paramValue"/> is not greater than <paramref name="max"/>.
        /// Otherwise it will throw an <see cref="ArgumentOutOfRangeException"/>.
        /// </summary>
        /// <typeparam name="TComparable">Any comparable value.</typeparam>
        /// <param name="paramValue">Object to be assumed not greater than <paramref name="max"/>.</param>
        /// <param name="max">Specifies the maximum value (included) of <paramref name="paramValue"/>.</param>
        /// <param name="paramName">The parameter name to be reported in the <see cref="ArgumentOutOfRangeException"/>.</param>
        public static void NotHigher<TComparable>(TComparable paramValue, TComparable max, string paramName)
            where TComparable : IComparable
        {
            if (paramValue.CompareTo(max) > 0)
            {
                throw new ArgumentOutOfRangeException(paramName, $"The specified value must not be higher than {max}.");
            }
        }

        /// <summary>
        /// Assumes that <paramref name="paramValue"/> is within the range of <paramref name="min"/> and <paramref name="max"/>.
        /// Otherwise it will throw an <see cref="ArgumentOutOfRangeException"/>.
        /// </summary>
        /// <typeparam name="TComparable">Any comparable value.</typeparam>
        /// <param name="paramValue">Object to be assumed in range of <paramref name="min"/> and <paramref name="max"/>.</param>
        /// <param name="min">Specifies the minimum value (included) of <paramref name="paramValue"/>.</param>
        /// <param name="max">Specifies the maximum value (included) of <paramref name="paramValue"/>.</param>
        /// <param name="paramName">The parameter name to be reported in the <see cref="ArgumentOutOfRangeException"/>.</param>
        public static void NotInRange<TComparable>(TComparable paramValue, TComparable min, TComparable max, string paramName)
            where TComparable : IComparable
        {
            if (paramValue.CompareTo(min) < 0)
            {
                throw new ArgumentOutOfRangeException(paramName, $"The specified value must not be less than {min}.");
            }

            if (paramValue.CompareTo(max) > 0)
            {
                throw new ArgumentOutOfRangeException(paramName, $"The specified value must not be higher than {max}.");
            }
        }
    }
}
