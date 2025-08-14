//-----------------------------------------------------------------------
// <copyright file="WheelAnimationManager.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the WheelAnimationManager class which represents a manager for wheel animations.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.ViewModel.Plot
{
    using System;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using Hausuebung3.Helper;
    using Hausuebung3.Model.Functions;
    using Hausuebung3.Model.Settings;

    /// <summary>
    /// Defines the <see cref="WheelAnimationManager" /> which represents a manager for wheel animations.
    /// </summary>
    public class WheelAnimationManager
    {
        /// <summary>
        /// Defines the wheel animator.
        /// </summary>
        private readonly WheelAnimator animator;

        /// <summary>
        /// Defines the animations.
        /// </summary>
        private readonly List<Task> animations;

        /// <summary>
        /// Defines the cancellation token source.
        /// </summary>
        private CancellationTokenSource cancellationTokenSource;

        /// <summary>
        /// Initializes a new instance of the <see cref="WheelAnimationManager"/> class.
        /// </summary>
        /// <param name="animator">The wheel animator.</param>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the animator is null.
        /// </exception>
        public WheelAnimationManager(WheelAnimator animator)
        {
            Validator.NotNull(animator, nameof(animator));
            this.animator = animator;
            this.animations = new List<Task>();
            this.cancellationTokenSource = new CancellationTokenSource();
        }

        /// <summary>
        /// Starts a new animation.
        /// </summary>
        /// <param name="function">The function to animate.</param>
        /// <param name="settings">The settings of the plot.</param>
        /// <exception cref="ArgumentNullException">
        /// Is raised if...
        /// ...the function is null or
        /// ...the settings are null.
        /// </exception>
        public void StartNewAnimation(PlotFunction function, PlotSettings settings)
        {
            Validator.NotNull(function, nameof(function));
            Validator.NotNull(settings, nameof(settings));
            var animation = this.animator.AnimateWheel(function, settings, this.cancellationTokenSource.Token);
            this.animations.Add(animation);
            this.RemoveAnimationWhenOver(animation);
        }

        /// <summary>
        /// Stops all running animations.
        /// </summary>
        public void StopAllAnimations()
        {
            if (this.animations.Count == 0)
            {
                return;
            }

            this.cancellationTokenSource.Cancel();
            this.cancellationTokenSource.Dispose();
            this.cancellationTokenSource = new CancellationTokenSource();
        }

        /// <summary>
        /// Removes the animation when its over.
        /// </summary>
        /// <param name="animation">The animation task.</param>
        private async void RemoveAnimationWhenOver(Task animation)
        {
            try
            {
                await animation;
            }
            finally
            {
                this.animations.Remove(animation);
            }
        }
    }
}
