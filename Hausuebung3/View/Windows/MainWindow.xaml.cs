//-----------------------------------------------------------------------
// <copyright file="MainWindow.xaml.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the MainWindow class which represents the interactionlogic for the main window.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.View.Windows
{
    using System.ComponentModel;
    using System.Windows;
    using Hausuebung3.ViewModel;

    /// <summary>
    /// Defines the <see cref="MainWindow"/> which represents the interaction logic for the main window.
    /// </summary>
    public partial class MainWindow : Window
    {
        /// <summary>
        /// Defines the view model.
        /// </summary>
        private MainWindowVM vm;

        /// <summary>
        /// Initializes a new instance of the <see cref="MainWindow"/> class.
        /// </summary>
        public MainWindow()
        {
            this.InitializeComponent();
            this.vm = new MainWindowVM();
            this.DataContext = this.vm;
        }

        /// <summary>
        /// Handle the exit of the application.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The event arguments.</param>
        private void Exit(object sender, CancelEventArgs e)
        {
            this.vm.SaveState();
        }

        /// <summary>
        /// Handles the loaded window.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The event arguments.</param>
        private void LoadedHandler(object sender, RoutedEventArgs e)
        {
            this.vm.LoadState();
        }
    }
}
