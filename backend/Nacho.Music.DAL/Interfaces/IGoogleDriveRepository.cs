namespace Nacho.Music.DAL.Interfaces;

public interface IGoogleDriveRepository
{
    Task<Stream?> DownloadFileAsync(string fileId);
    Task<string?> GetFileMetadataAsync(string fileId);
    Task<IEnumerable<string>> ListFilesInFolderAsync(string folderId);
}
