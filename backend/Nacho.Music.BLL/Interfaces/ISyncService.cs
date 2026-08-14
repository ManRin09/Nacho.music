namespace Nacho.Music.BLL.Interfaces;

public interface ISyncService
{
    Task SyncFromDriveAsync(string folderId, Guid playlistId);
}
