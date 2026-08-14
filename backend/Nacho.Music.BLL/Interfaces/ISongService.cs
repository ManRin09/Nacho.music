using Nacho.Music.Entities.Models;

namespace Nacho.Music.BLL.Interfaces;

public interface ISongService
{
    Task<Song?> GetByIdAsync(Guid id);
    Task<IEnumerable<Song>> GetByPlaylistAsync(Guid playlistId);
    Task AddToPlaylistAsync(Song song);
    Task UpdateAsync(Song song);
    Task RemoveAsync(Guid id);
}
