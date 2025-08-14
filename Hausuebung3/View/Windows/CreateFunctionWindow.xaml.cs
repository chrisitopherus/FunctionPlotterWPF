//-----------------------------------------------------------------------
// <copyright file="CreateFunctionWindow.xaml.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the CreateFunctionWindow class which represents the interactionlogic for the create function window.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.View.Windows
{
    using System;
    using System.Windows;
    using Hausuebung3.Helper;
    using Hausuebung3.ViewModel;

    /// <summary>
    /// Defines the <see cref="CreateFunctionWindow"/> which represents the interaction logic for the create function window.
    /// </summary>
    public partial class CreateFunctionWindow : Window
    {
        /// <summary>
        /// Defines the view model.
        /// </summary>
        private CreateFunctionWindowVM vm;

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateFunctionWindow"/> class.
        /// </summary>
        /// <param name="vm">The view model.</param>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the view model is null.
        /// </exception>
        public CreateFunctionWindow(CreateFunctionWindowVM vm)
        {
            Validator.NotNull(vm, nameof(vm));
            this.InitializeComponent();
            this.vm = vm;
            this.vm.OnRequestClose += this.OnCloseRequestHandler;
            this.DataContext = this.vm;
        }

        /// <summary>
        /// Handles a close request.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The event arguments.</param>
        private void OnCloseRequestHandler(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
