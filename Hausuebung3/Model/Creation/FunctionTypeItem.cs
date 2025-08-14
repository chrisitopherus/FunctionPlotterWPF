//-----------------------------------------------------------------------
// <copyright file="FunctionTypeItem.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the FunctionTypeItem class which represents an function type which is used in a list.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.Model.Creation
{
    using System;
    using Hausuebung3.Helper;
    using Hausuebung3.Model.Functions;

    /// <summary>
    /// Defines the <see cref="FunctionTypeItem" /> which represents an function type which is used in a list.
    /// </summary>
    public class FunctionTypeItem
    {
        /// <summary>
        /// Defines the type it represents.
        /// </summary>
        private FunctionType type;

        /// <summary>
        /// Defines the name.
        /// </summary>
        private string name;

        /// <summary>
        /// Initializes a new instance of the <see cref="FunctionTypeItem"/> class.
        /// </summary>
        /// <param name="name">The name of the item.</param>
        /// <param name="type">The type of the function it represents.</param>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the name is null.
        /// </exception>
        public FunctionTypeItem(string name, FunctionType type)
        {
            this.Name = name;
            this.Type = type;
        }

        /// <summary>
        /// Gets the type it represents.
        /// </summary>
        /// <value>The type it represents.</value>
        public FunctionType Type
        {
            get
            {
                return this.type;
            }

            private set
            {
                this.type = value;
            }
        }

        /// <summary>
        /// Gets the name of the item.
        /// </summary>
        /// <value>The name of the item.</value>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the name is null.
        /// </exception>
        public string Name
        {
            get
            {
                return this.name;
            }

            private set
            {
                Validator.NotNull(value, nameof(this.Name));
                this.name = value;
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether it needs specification.
        /// </summary>
        /// <value>Whether it needs specification.</value>
        public bool NeedSpecification { get; set; }
    }
}
