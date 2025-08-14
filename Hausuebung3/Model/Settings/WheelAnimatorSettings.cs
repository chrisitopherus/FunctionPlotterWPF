//-----------------------------------------------------------------------
// <copyright file="WheelAnimatorSettings.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the WheelAnimatorSettings class which represents the settings of a wheel animator.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.Model.Settings
{
    using System;
    using Hausuebung3.Helper;

    /// <summary>
    /// Defines the <see cref="WheelAnimatorSettings" /> which represents the settings of a wheel animator.
    /// </summary>
    public class WheelAnimatorSettings
    {
        /// <summary>
        /// Defines the duration of the animation in milliseconds.
        /// </summary>
        private double durationMs;

        /// <summary>
        /// Defines the amount of animation steps.
        /// </summary>
        private int steps;

        /// <summary>
        /// Initializes a new instance of the <see cref="WheelAnimatorSettings"/> class.
        /// </summary>
        /// <param name="durationMs">The duration in milliseconds.</param>
        /// <param name="steps">The amount of steps.</param>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Is raised if...
        /// ...the duration is less than 1 or
        /// ...the steps are less than 1.
        /// </exception>
        public WheelAnimatorSettings(double durationMs, int steps)
        {
            this.DurationMs = durationMs;
            this.Steps = steps;
        }

        /// <summary>
        /// Gets the delay between steps in milliseconds.
        /// </summary>
        /// <value>The delay between steps in milliseconds.</value>
        public int DelayMs
        {
            get
            {
                return Convert.ToInt32(this.DurationMs / this.Steps);
            }
        }

        /// <summary>
        /// Gets the duration of the animation in milliseconds.
        /// </summary>
        /// <value>The duration of the animation in milliseconds.</value>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Is raised if the duration is less than 1.
        /// </exception>
        public double DurationMs
        {
            get
            {
                return this.durationMs;
            }

            private set
            {
                Validator.NotLower(value, 1, nameof(this.DurationMs));
                this.durationMs = value;
            }
        }

        /// <summary>
        /// Gets the amount of steps.
        /// </summary>
        /// <value>The amount of steps.</value>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Is raised if the amount of steps is less than 1.
        /// </exception>
        public int Steps
        {
            get
            {
                return this.steps;
            }

            private set
            {
                Validator.NotLower(value, 1, nameof(this.Steps));
                this.steps = value;
            }
        }
    }
}
