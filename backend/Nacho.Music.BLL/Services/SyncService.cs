using Nacho.Music.BLL.Interfaces;
using Nacho.Music.DAL.Interfaces;

namespace Nacho.Music.BLL.Services;

public class SyncService : ISyncService
{
    private readonly IGoogleDriveRepository _driveRepository;
    private readonly ISongRepository _songRepository;

    public SyncService(IGoogleDriveRepository driveRepository, ISongRepository songRepository)
    {
        _driveRepository = driveRepository;
        _songRepository = songRepository;
    }

    public Task SyncFromDriveAsync(string folderId, Guid playlistId) => throw new NotImplementedException();
}
