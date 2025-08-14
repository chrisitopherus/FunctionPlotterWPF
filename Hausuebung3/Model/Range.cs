//-----------------------------------------------------------------------
// <copyright file="Range.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the Range class which represents a range of two values.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.Model
{
    /// <summary>
    /// Defines the <see cref="Range" /> which represents a range of two values.
    /// </summary>
    public class Range
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Range"/> class.
        /// </summary>
        /// <param name="start">The start value.</param>
        /// <param name="end">The end value.</param>
        public Range(double start, double end)
        {
            this.Start = start;
            this.End = end;
        }

        /// <summary>
        /// Gets or sets the start value.
        /// </summary>
        /// <value>The start value.</value>
        public double Start { get; set; }

        /// <summary>
        /// Gets or sets the end value.
        /// </summary>
        /// <value>The end value.</value>
        public double End { get; set; }
    }
}
