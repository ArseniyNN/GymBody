using System;
using System.Collections.Generic;
using System.Text;

namespace GymBody.Application.Interfaces
{
    public interface IFileStorageService
    {
        Task<string> SaveFileAsync(Stream fileStream, string fileName, string folder, CancellationToken cancellationToken = default);
        Task DeleteFileAsync( string filePath, CancellationToken cancellationToken = default);
    }
}
