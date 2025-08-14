//-----------------------------------------------------------------------
// <copyright file="IFileService.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the IFileService interface which represents a service for reading and writing files.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.Service
{
    /// <summary>
    /// Defines the <see cref="IFileService" /> which represents a service for reading and writing files.
    /// </summary>
    public interface IFileService
    {
        /// <summary>
        /// Reads a file to a buffer.
        /// </summary>
        /// <param name="path">The path to the file.</param>
        /// <returns>The buffer.</returns>
        byte[] Read(string path);

        /// <summary>
        /// Writes a buffer to a file.
        /// </summary>
        /// <param name="path">The path of the file.</param>
        /// <param name="buffer">The buffer to write.</param>
        void Write(string path, byte[] buffer);
    }
}
