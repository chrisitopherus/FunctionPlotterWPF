//-----------------------------------------------------------------------
// <copyright file="INotifyUpdate.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the INotifyUpdate interface which represents something that notifies about any update.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.Helper
{
    using System;

    /// <summary>
    /// Defines the <see cref="INotifyUpdate{TEventArgs}" /> which represents something that notifies about any update.
    /// </summary>
    /// <typeparam name="TEventArgs">The event arguments.</typeparam>
    public interface INotifyUpdate<TEventArgs>
    {
        /// <summary>
        /// Is fired if an update occurs.
        /// </summary>
        event EventHandler<TEventArgs> OnUpdate;
    }
}
