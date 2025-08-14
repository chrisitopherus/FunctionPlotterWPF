//-----------------------------------------------------------------------
// <copyright file="FileService.cs" company="FHWN">
//     Copyright (c) FHWN. All rights reserved.
// </copyright>
// <summary>
//      Contains the FileService class which represents a service for reading and writing files.
// </summary>
//-----------------------------------------------------------------------

namespace Hausuebung3.Service
{
    using System;
    using System.IO;
    using Hausuebung3.Helper;

    /// <summary>
    /// Defines the <see cref="FileService" /> which represents a service for reading and writing files.
    /// </summary>
    public class FileService : IFileService
    {
        /// <summary>
        /// Reads a file to a buffer.
        /// </summary>
        /// <param name="path">The path to the file.</param>
        /// <returns>The buffer.</returns>
        /// <exception cref="ArgumentNullException">
        /// Is raised if the path is null.
        /// </exception>
        public byte[] Read(string path)
        {
            Validator.NotNull(path, nameof(path));
            var file = new FileInfo(path);
            using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.None))
            {
                var buffer = new byte[file.Length];
                fs.Read(buffer, 0, buffer.Length);
                return buffer;
            }
        }

        /// <summary>
        /// Writes a buffer to a file.
        /// </summary>
        /// <param name="path">The path of the file.</param>
        /// <param name="buffer">The buffer to write.</param>
        /// <exception cref="ArgumentNullException">
        /// Is raised if...
        /// ...the path is null or
        /// ...the buffer is null.
        /// </exception>
        public void Write(string path, byte[] buffer)
        {
            Validator.NotNull(path, nameof(path));
            Validator.NotNull(buffer, nameof(buffer));
            using (var fs = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                fs.Write(buffer, 0, buffer.Length);
            }
        }
    }
}
