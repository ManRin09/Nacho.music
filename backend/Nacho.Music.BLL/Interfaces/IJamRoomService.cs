using Nacho.Music.Entities.Models;

namespace Nacho.Music.BLL.Interfaces;

public interface IJamRoomService
{
    Task<JamRoom?> GetByIdAsync(Guid id);
    Task<IEnumerable<JamRoom>> GetActiveRoomsAsync();
    Task CreateAsync(JamRoom room);
    Task CloseRoomAsync(Guid id);
}
