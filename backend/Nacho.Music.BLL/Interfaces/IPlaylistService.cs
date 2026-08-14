using Nacho.Music.Entities.Models;

namespace Nacho.Music.BLL.Interfaces;

public interface IPlaylistService
{
    Task<Playlist?> GetByIdAsync(Guid id);
    Task<IEnumerable<Playlist>> GetByOwnerAsync(Guid ownerId);
    Task CreateAsync(Playlist playlist);
    Task UpdateAsync(Playlist playlist);
    Task DeleteAsync(Guid id);
}
