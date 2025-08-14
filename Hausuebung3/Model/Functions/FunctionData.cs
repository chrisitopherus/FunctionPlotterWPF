//-----------------------------------------------------------------------
// <copyright file="FunctionData.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the FunctionData class which represents a collection of data of a function.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.Model.Functions
{
    using System;
    using System.Collections.Generic;
    using System.Windows;
    using Hausuebung3.Helper;

    /// <summary>
    /// Defines the <see cref="FunctionData" /> which represents a collection of data of a function.
    /// </summary>
    public class FunctionData
    {
        /// <summary>
        /// Defines the points of the function.
        /// </summary>
        private IEnumerable<Point> values;

        /// <summary>
        /// Defines the configuration of the function.
        /// </summary>
        private FunctionConfiguration configuration;

        /// <summary>
        /// Initializes a new instance of the <see cref="FunctionData"/> class.
        /// </summary>
        /// <param name="values">The values of the function.</param>
        /// <param name="configuration">The configuration of the function.</param>
        /// <exception cref="ArgumentNullException">
        /// Is raised if...
        /// ...the values are null or
        /// ...the configuration is null.
        /// </exception>
        public FunctionData(IEnumerable<Point> values, FunctionConfiguration configuration)
        {
            this.Values = values;
            this.Configuration = configuration;
        }

        /// <summary>
        /// Gets the function values.
        /// </summary>
        /// <value>The function values.</value>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the values are null.
        /// </exception>
        public IEnumerable<Point> Values
        {
            get
            {
                return this.values;
            }

            private set
            {
                Validator.NotNull(value, nameof(this.Values));
                this.values = value;
            }
        }

        /// <summary>
        /// Gets the configuration of the function.
        /// </summary>
        /// <value>The configuration of the function.</value>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the configuration is null.
        /// </exception>
        public FunctionConfiguration Configuration
        {
            get
            {
                return this.configuration;
            }

            private set
            {
                Validator.NotNull(value, nameof(this.Configuration));
                this.configuration = value;
            }
        }
    }
}
