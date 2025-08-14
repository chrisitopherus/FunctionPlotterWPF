//-----------------------------------------------------------------------
// <copyright file="FunctionParameter.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the FunctionParameter class which represents a function parameter.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.Model.Functions
{
    using System;
    using Hausuebung3.Helper;

    /// <summary>
    /// Defines the <see cref="FunctionParameter" /> which represents a function parameter.
    /// </summary>
    public class FunctionParameter : NotifyPropertyChanged
    {
        /// <summary>
        /// Defines the name.
        /// </summary>
        private string name;

        /// <summary>
        /// Defines the value.
        /// </summary>
        private double value;

        /// <summary>
        /// Initializes a new instance of the <see cref="FunctionParameter"/> class.
        /// </summary>
        /// <param name="name">The name of the parameter.</param>
        /// <param name="value">The value of the parameter.</param>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the name is null.
        /// </exception>
        public FunctionParameter(string name, double value = 0)
        {
            this.Name = name;
            this.Value = value;
        }

        /// <summary>
        /// Gets or sets the name of the parameter.
        /// </summary>
        /// <value>The name of the parameter.</value>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the name is null.
        /// </exception>
        public string Name
        {
            get
            {
                return this.name;
            }

            set
            {
                Validator.NotNull(value, nameof(this.Name));
                this.name = value;
                this.FireOnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets the value of the parameter.
        /// </summary>
        /// <value>The value of the parameter.</value>
        public double Value
        {
            get
            {
                return this.value;
            }

            set
            {
                this.value = value;
                this.FireOnPropertyChanged();
            }
        }
    }
}
