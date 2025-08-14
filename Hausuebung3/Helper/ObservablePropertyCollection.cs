//-----------------------------------------------------------------------
// <copyright file="ObservablePropertyCollection.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the ObservablePropertyCollection class which represents a collection which notifies if any property changed.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.Helper
{
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.Collections.Specialized;
    using System.ComponentModel;

    /// <summary>
    /// Defines the <see cref="ObservablePropertyCollection{TItem}" /> which represents a collection which notifies if any property changed.
    /// </summary>
    /// <typeparam name="TItem">Item of the collection.</typeparam>
    public class ObservablePropertyCollection<TItem> : ObservableCollection<TItem>, INotifyUpdate<EventArgs>
        where TItem : INotifyPropertyChanged
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ObservablePropertyCollection{TItem}"/> class.
        /// </summary>
        public ObservablePropertyCollection()
        {
            this.CollectionChanged += this.CollectionChangedHandler;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ObservablePropertyCollection{TItem}"/> class.
        /// </summary>
        /// <param name="collection">The collection to initialize with.</param>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the collection is null.
        /// </exception>
        public ObservablePropertyCollection(IEnumerable<TItem> collection)
            : base(collection)
        {
            this.CollectionChanged += this.CollectionChangedHandler;
        }

        /// <summary>
        /// Is fired if any update occurs.
        /// </summary>
        public event EventHandler<EventArgs> OnUpdate;

        /// <summary>
        /// Fires the <see cref="OnUpdate"/> event.
        /// </summary>
        /// <param name="e">The event arguments.</param>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the event arguments are null.
        /// </exception>
        protected virtual void FireOnUpdate(EventArgs e)
        {
            Validator.NotNull(e, nameof(e));
            this.OnUpdate?.Invoke(this, e);
        }

        /// <summary>
        /// Handler for property changes inside the collection.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The event arguments.</param>
        private void PropertyChangedHandler(object sender, PropertyChangedEventArgs e)
        {
            this.FireOnUpdate(EventArgs.Empty);
        }

        /// <summary>
        /// Handler for changes of the collection.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The event arguments.</param>
        private void CollectionChangedHandler(object sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.Action == NotifyCollectionChangedAction.Add)
            {
                foreach (TItem item in e.NewItems)
                {
                    item.PropertyChanged += this.PropertyChangedHandler;
                }
            }
            else if (e.Action == NotifyCollectionChangedAction.Remove)
            {
                foreach (TItem item in e.OldItems)
                {
                    item.PropertyChanged -= this.PropertyChangedHandler;
                }
            }
        }
    }
}
