using Nacho.Music.Entities.Models;

namespace Nacho.Music.DAL.Interfaces;

public interface IPlaylistRepository
{
    Task<Playlist?> GetByIdAsync(Guid id);
    Task<IEnumerable<Playlist>> GetByOwnerIdAsync(Guid ownerId);
    Task<IEnumerable<Playlist>> GetAllAsync();
    Task AddAsync(Playlist entity);
    Task UpdateAsync(Playlist entity);
    Task DeleteAsync(Guid id);
}
