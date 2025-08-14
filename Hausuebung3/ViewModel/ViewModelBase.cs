//-----------------------------------------------------------------------
// <copyright file="ViewModelBase.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the abstract ViewModelBase class which represents the basis of a view model.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.ViewModel
{
    using System;
    using System.ComponentModel;
    using System.Runtime.CompilerServices;
    using System.Windows;
    using Hausuebung3.Helper;

    /// <summary>
    /// Defines the abstract <see cref="ViewModelBase" /> which represents the basis of a view model.
    /// </summary>
    public abstract class ViewModelBase : DependencyObject, INotifyPropertyChanged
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
