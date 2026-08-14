using Nacho.Music.BLL.Interfaces;
using Nacho.Music.DAL.Interfaces;
using Nacho.Music.Entities.Models;

namespace Nacho.Music.BLL.Services;

public class PlaylistService : IPlaylistService
{
    private readonly IPlaylistRepository _playlistRepository;

    public PlaylistService(IPlaylistRepository playlistRepository)
    {
        _playlistRepository = playlistRepository;
    }

    public Task<Playlist?> GetByIdAsync(Guid id) => throw new NotImplementedException();
    public Task<IEnumerable<Playlist>> GetByOwnerAsync(Guid ownerId) => throw new NotImplementedException();
    public Task CreateAsync(Playlist playlist) => throw new NotImplementedException();
    public Task UpdateAsync(Playlist playlist) => throw new NotImplementedException();
    public Task DeleteAsync(Guid id) => throw new NotImplementedException();
}
