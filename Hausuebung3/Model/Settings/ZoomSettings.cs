//-----------------------------------------------------------------------
// <copyright file="ZoomSettings.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the ZoomSettings class which represents the settings of the zoom.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.Model.Settings
{
    using System;
    using Hausuebung3.Helper;

    /// <summary>
    /// Defines the <see cref="ZoomSettings" /> which represents the settings of the zoom.
    /// </summary>
    public class ZoomSettings : NotifyPropertyChanged
    {
        /// <summary>
        /// Defines the whether zooming is active.
        /// </summary>
        private bool isActive = false;

        /// <summary>
        /// Defines the current zoom rectangle.
        /// </summary>
        private ZoomRectangle zoomRect;

        /// <summary>
        /// Initializes a new instance of the <see cref="ZoomSettings"/> class.
        /// </summary>
        public ZoomSettings()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ZoomSettings"/> class.
        /// </summary>
        /// <param name="rectInformation">The zoom rectangle.</param>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the zoom rectangle is null.
        /// </exception>
        public ZoomSettings(ZoomRectangle rectInformation)
        {
            Validator.NotNull(rectInformation, nameof(rectInformation));
            this.ZoomRectangle = rectInformation;
        }

        /// <summary>
        /// Gets or sets a value indicating whether zooming is active.
        /// </summary>
        /// <value>Whether zooming is active.</value>
        public bool IsActive
        {
            get
            {
                return this.isActive;
            }

            set
            {
                this.isActive = value;
                this.FireOnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets the zoom rectangle.
        /// </summary>
        /// <value>The zoom rectangle.</value>
        public ZoomRectangle ZoomRectangle
        {
            get
            {
                return this.zoomRect;
            }

            set
            {
                this.zoomRect = value;
            }
        }
    }
}
