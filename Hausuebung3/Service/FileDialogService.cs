//-----------------------------------------------------------------------
// <copyright file="FileDialogService.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the FileDialogService class which represents a service for showing dialogs for opening and saving files.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.Service
{
    using System;
    using Hausuebung3.Helper;
    using Microsoft.Win32;

    /// <summary>
    /// Defines the <see cref="FileDialogService"/> which represents a service for showing dialogs for opening and saving files.
    /// </summary>
    public class FileDialogService : IFileDialogService
    {
        /// <summary>
        /// Shows a dialog for opening a file.
        /// </summary>
        /// <param name="filter">Specifies what files should be filtered.</param>
        /// <returns>The path of the selected file.</returns>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the filter is null.
        /// </exception>
        public string ShowOpenFileDialog(string filter = "All Files (*.*)|*.*")
        {
            Validator.NotNull(filter, nameof(filter));
            OpenFileDialog openFileDialog = new OpenFileDialog()
            {
                Filter = filter
            };

            if (openFileDialog.ShowDialog() == true)
            {
                return openFileDialog.FileName;
            }

            return null;
        }

        /// <summary>
        /// Shows a dialog for saving a file.
        /// </summary>
        /// <param name="filter">Specifies what files should be filtered.</param>
        /// <returns>The path of the selected file destination.</returns>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the filter is null.
        /// </exception>
        public string ShowSaveFileDialog(string filter = "All Files (*.*)|*.*")
        {
            Validator.NotNull(filter, nameof(filter));
            SaveFileDialog saveFileDialog = new SaveFileDialog()
            {
                Filter = filter
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                return saveFileDialog.FileName;
            }

            return null;
        }
    }
}
