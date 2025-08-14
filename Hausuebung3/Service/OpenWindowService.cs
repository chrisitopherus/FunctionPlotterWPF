//-----------------------------------------------------------------------
// <copyright file="OpenWindowService.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the OpenWindowService class which represents a service for opening windows.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.Service
{
    using System;
    using Hausuebung3.Helper;
    using Hausuebung3.View.Windows;

    /// <summary>
    /// Defines the <see cref="OpenWindowService" /> which represents a service for opening windows.
    /// </summary>
    public class OpenWindowService : IOpenWindowService
    {
        /// <summary>
        /// Open a function creation window.
        /// </summary>
        /// <param name="window">The window.</param>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the window is null.
        /// </exception>
        public void OpenFunctionCreationWindow(CreateFunctionWindow window)
        {
            Validator.NotNull(window, nameof(window));
            window.Show();
        }
    }
}
