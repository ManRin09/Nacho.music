using Nacho.Music.BLL.Interfaces;
using Nacho.Music.DAL.Interfaces;
using Nacho.Music.Entities.Models;

namespace Nacho.Music.BLL.Services;

public class JamRoomService : IJamRoomService
{
    private readonly IJamRoomRepository _jamRoomRepository;

    public JamRoomService(IJamRoomRepository jamRoomRepository)
    {
        _jamRoomRepository = jamRoomRepository;
    }

    public Task<JamRoom?> GetByIdAsync(Guid id) => throw new NotImplementedException();
    public Task<IEnumerable<JamRoom>> GetActiveRoomsAsync() => throw new NotImplementedException();
    public Task CreateAsync(JamRoom room) => throw new NotImplementedException();
    public Task CloseRoomAsync(Guid id) => throw new NotImplementedException();
}
