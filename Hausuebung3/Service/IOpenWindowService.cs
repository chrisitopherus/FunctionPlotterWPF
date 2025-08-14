//-----------------------------------------------------------------------
// <copyright file="IOpenWindowService.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the IOpenWindowService interface which represents a service for opening windows.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.Service
{
    using Hausuebung3.View.Windows;

    /// <summary>
    /// Defines the <see cref="IOpenWindowService" /> which represents a service for opening windows.
    /// </summary>
    public interface IOpenWindowService
    {
        /// <summary>
        /// Open a function creation window.
        /// </summary>
        /// <param name="window">The window.</param>
        void OpenFunctionCreationWindow(CreateFunctionWindow window);
    }
}
