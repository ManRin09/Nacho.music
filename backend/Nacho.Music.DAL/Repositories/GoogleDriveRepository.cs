using Nacho.Music.DAL.Interfaces;

namespace Nacho.Music.DAL.Repositories;

public class GoogleDriveRepository : IGoogleDriveRepository
{
    // TODO: Inyectar Google.Apis.Drive.v3.DriveService

    public Task<Stream?> DownloadFileAsync(string fileId) => throw new NotImplementedException();
    public Task<string?> GetFileMetadataAsync(string fileId) => throw new NotImplementedException();
    public Task<IEnumerable<string>> ListFilesInFolderAsync(string folderId) => throw new NotImplementedException();
}
