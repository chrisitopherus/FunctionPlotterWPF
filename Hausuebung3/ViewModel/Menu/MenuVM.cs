//-----------------------------------------------------------------------
// <copyright file="MenuVM.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the MenuVM class which represents the view model for the menu.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.ViewModel.Menu
{
    using System;
    using Hausuebung3.Helper;
    using Hausuebung3.Service;
    using Hausuebung3.ViewModel.Command;

    /// <summary>
    /// Defines the <see cref="MenuVM" /> which represents the view model for the menu.
    /// </summary>
    public class MenuVM : ViewModelBase
    {
        /// <summary>
        /// Defines the file dialog service.
        /// </summary>
        private IFileDialogService fileDialogService;

        /// <summary>
        /// Defines the import command.
        /// </summary>
        private ActionCommand importCommand;

        /// <summary>
        /// Defines the export command.
        /// </summary>
        private ActionCommand exportCommand;

        /// <summary>
        /// Initializes a new instance of the <see cref="MenuVM"/> class.
        /// </summary>
        /// <param name="fileDialogService">The file dialog service.</param>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the file dialog service is null.
        /// </exception>
        public MenuVM(IFileDialogService fileDialogService)
        {
            Validator.NotNull(fileDialogService, nameof(fileDialogService));
            this.fileDialogService = fileDialogService;
            this.ImportCommand = new ActionCommand(
                this.OpenImportDialog,
                () => true);
            this.ExportCommand = new ActionCommand(
                this.OpenExportDialog,
                () => true);
        }

        /// <summary>
        /// Is fired on an import request.
        /// </summary>
        public event EventHandler<MenuVMPathEventArgs> OnImportRequest;

        /// <summary>
        /// Is fired on an export request.
        /// </summary>
        public event EventHandler<MenuVMPathEventArgs> OnExportRequest;

        /// <summary>
        /// Gets the import command.
        /// </summary>
        /// <value>The import command.</value>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the command is null.
        /// </exception>
        public ActionCommand ImportCommand
        {
            get
            {
                return this.importCommand;
            }

            private set
            {
                Validator.NotNull(value, nameof(this.ImportCommand));
                this.importCommand = value;
            }
        }

        /// <summary>
        /// Gets the export command.
        /// </summary>
        /// <value>The export command.</value>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the command is null.
        /// </exception>
        public ActionCommand ExportCommand
        {
            get
            {
                return this.exportCommand;
            }

            private set
            {
                Validator.NotNull(value, nameof(this.ExportCommand));
                this.exportCommand = value;
            }
        }

        /// <summary>
        /// Opens an import dialog.
        /// </summary>
        public void OpenImportDialog()
        {
            string path = this.fileDialogService.ShowOpenFileDialog("Function Plotter File (*.fplot)|*.fplot");
            if (path == null)
            {
                return;
            }

            this.FireOnImportRequest(new MenuVMPathEventArgs(path));
        }

        /// <summary>
        /// Opens an export dialog.
        /// </summary>
        public void OpenExportDialog()
        {
            string path = this.fileDialogService.ShowSaveFileDialog("Function Plotter File (*.fplot)|*.fplot");
            if (path == null)
            {
                return;
            }

            this.FireOnExportRequest(new MenuVMPathEventArgs(path));
        }

        /// <summary>
        /// Fires the <see cref="OnImportRequest"/> event.
        /// </summary>
        /// <param name="e">The event arguments.</param>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the event arguments are null.
        /// </exception>
        protected virtual void FireOnImportRequest(MenuVMPathEventArgs e)
        {
            Validator.NotNull(e, nameof(e));
            this.OnImportRequest(this, e);
        }

        /// <summary>
        /// Fires the <see cref="OnExportRequest"/> event.
        /// </summary>
        /// <param name="e">The event arguments.</param>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the event arguments are null.
        /// </exception>
        protected virtual void FireOnExportRequest(MenuVMPathEventArgs e)
        {
            Validator.NotNull(e, nameof(e));
            this.OnExportRequest(this, e);
        }
    }
}
