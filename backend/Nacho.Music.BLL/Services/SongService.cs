using Nacho.Music.BLL.Interfaces;
using Nacho.Music.DAL.Interfaces;
using Nacho.Music.Entities.Models;

namespace Nacho.Music.BLL.Services;

public class SongService : ISongService
{
    private readonly ISongRepository _songRepository;

    public SongService(ISongRepository songRepository)
    {
        _songRepository = songRepository;
    }

    public Task<Song?> GetByIdAsync(Guid id) => throw new NotImplementedException();
    public Task<IEnumerable<Song>> GetByPlaylistAsync(Guid playlistId) => throw new NotImplementedException();
    public Task AddToPlaylistAsync(Song song) => throw new NotImplementedException();
    public Task UpdateAsync(Song song) => throw new NotImplementedException();
    public Task RemoveAsync(Guid id) => throw new NotImplementedException();
}
