//-----------------------------------------------------------------------
// <copyright file="IFileDialogService.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the IFileDialogService interface which represents a service for showing dialogs for opening and saving files.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.Service
{
    /// <summary>
    /// Defines the <see cref="IFileDialogService"/> interface which represents a service for showing dialogs for opening and saving files.
    /// </summary>
    public interface IFileDialogService
    {
        /// <summary>
        /// Shows a dialog for opening a file.
        /// </summary>
        /// <param name="filter">Specifies what files should be filtered.</param>
        /// <returns>The path of the selected file.</returns>
        string ShowOpenFileDialog(string filter);

        /// <summary>
        /// Shows a dialog for saving a file.
        /// </summary>
        /// <param name="filter">Specifies what files should be filtered.</param>
        /// <returns>The path of the selected file destination.</returns>
        string ShowSaveFileDialog(string filter);
    }
}
