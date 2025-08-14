//-----------------------------------------------------------------------
// <copyright file="MenuVMPathEventArgs.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the MenuVMPathEventArgs class which represents event arguments with a path.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.ViewModel.Menu
{
    using System;
    using Hausuebung3.Helper;

    /// <summary>
    /// Defines the <see cref="MenuVMPathEventArgs" /> which represents event arguments with a path.
    /// </summary>
    public class MenuVMPathEventArgs : EventArgs
    {
        /// <summary>
        /// Defines the path.
        /// </summary>
        private string path;

        /// <summary>
        /// Initializes a new instance of the <see cref="MenuVMPathEventArgs"/> class.
        /// </summary>
        /// <param name="path">The specified path.</param>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the path is null.
        /// </exception>
        public MenuVMPathEventArgs(string path)
        {
            this.Path = path;
        }

        /// <summary>
        /// Gets the path.
        /// </summary>
        /// <value>The specified path.</value>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the path is null.
        /// </exception>
        public string Path
        {
            get
            {
                return this.path;
            }

            private set
            {
                Validator.NotNull(value, nameof(this.Path));
                this.path = value;
            }
        }
    }
}
