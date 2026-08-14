using Nacho.Music.Entities.Models;

namespace Nacho.Music.DAL.Interfaces;

public interface IJamRoomRepository
{
    Task<JamRoom?> GetByIdAsync(Guid id);
    Task<IEnumerable<JamRoom>> GetActiveRoomsAsync();
    Task AddAsync(JamRoom entity);
    Task UpdateAsync(JamRoom entity);
    Task DeleteAsync(Guid id);
}
