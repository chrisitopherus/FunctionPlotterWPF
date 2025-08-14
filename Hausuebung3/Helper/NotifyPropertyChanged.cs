//-----------------------------------------------------------------------
// <copyright file="NotifyPropertyChanged.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the NotifyPropertyChanged class which represents something that notifies about property changes.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.Helper
{
    using System;
    using System.ComponentModel;
    using System.Runtime.CompilerServices;

    /// <summary>
    /// Defines the <see cref="NotifyPropertyChanged" /> which represents something that notifies about property changes.
    /// </summary>
    public class NotifyPropertyChanged : INotifyPropertyChanged
    {
        /// <summary>
        /// Is fired if a property changed.
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// Fires the <see cref="PropertyChanged"/> event, which should be fired if a property changed.
        /// </summary>
        /// <param name="propertyName">The name of the property.</param>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the property name is null.
        /// </exception>
        protected virtual void FireOnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            Validator.NotNull(propertyName, nameof(propertyName));
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
