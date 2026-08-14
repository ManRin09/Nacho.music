using Nacho.Music.Entities.Models;

namespace Nacho.Music.DAL.Interfaces;

public interface ISongRepository
{
    Task<Song?> GetByIdAsync(Guid id);
    Task<IEnumerable<Song>> GetByPlaylistIdAsync(Guid playlistId);
    Task AddAsync(Song entity);
    Task UpdateAsync(Song entity);
    Task DeleteAsync(Guid id);
}
