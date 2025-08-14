//-----------------------------------------------------------------------
// <copyright file="Track.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the Track class which represents a track between two points.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.Model
{
    using System.Windows;

    /// <summary>
    /// Defines the <see cref="Track" /> which represents a track between two points.
    /// </summary>
    public class Track
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Track"/> class.
        /// </summary>
        /// <param name="start">The start point.</param>
        /// <param name="end">The end point.</param>
        public Track(Point start, Point end)
        {
            this.Start = start;
            this.End = end;
        }

        /// <summary>
        /// Gets or sets the start point.
        /// </summary>
        /// <value>The start point.</value>
        public Point Start { get; set; }

        /// <summary>
        /// Gets or sets the end point.
        /// </summary>
        /// <value>The end point.</value>
        public Point End { get; set; }
    }
}
