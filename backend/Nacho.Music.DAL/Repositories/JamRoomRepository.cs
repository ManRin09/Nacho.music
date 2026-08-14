using Nacho.Music.DAL.Data;
using Nacho.Music.DAL.Interfaces;
using Nacho.Music.Entities.Models;

namespace Nacho.Music.DAL.Repositories;

public class JamRoomRepository : IJamRoomRepository
{
    private readonly AppDbContext _context;

    public JamRoomRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<JamRoom?> GetByIdAsync(Guid id) => throw new NotImplementedException();
    public Task<IEnumerable<JamRoom>> GetActiveRoomsAsync() => throw new NotImplementedException();
    public Task AddAsync(JamRoom entity) => throw new NotImplementedException();
    public Task UpdateAsync(JamRoom entity) => throw new NotImplementedException();
    public Task DeleteAsync(Guid id) => throw new NotImplementedException();
}
