//-----------------------------------------------------------------------
// <copyright file="NewFunctionEventArgs.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the NewFunctionEventArgs class which represents the event args for when a new function is created.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.Model.Creation
{
    using System;
    using Hausuebung3.Helper;
    using Hausuebung3.Model.Functions;

    /// <summary>
    /// Defines the <see cref="NewFunctionEventArgs" /> which represents the event args for when a new function is created.
    /// </summary>
    public class NewFunctionEventArgs : EventArgs
    {
        /// <summary>
        /// Defines the created function.
        /// </summary>
        private PlotFunction function;

        /// <summary>
        /// Initializes a new instance of the <see cref="NewFunctionEventArgs"/> class.
        /// </summary>
        /// <param name="function">The created function.</param>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the function is null.
        /// </exception>
        public NewFunctionEventArgs(PlotFunction function)
        {
            this.Function = function;
        }

        /// <summary>
        /// Gets the created function.
        /// </summary>
        /// <value>The created function.</value>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the function is null.
        /// </exception>
        public PlotFunction Function
        {
            get
            {
                return this.function;
            }

            private set
            {
                Validator.NotNull(value, nameof(this.Function));
                this.function = value;
            }
        }
    }
}
