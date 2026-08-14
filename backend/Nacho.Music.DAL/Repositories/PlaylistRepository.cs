using Nacho.Music.DAL.Data;
using Nacho.Music.DAL.Interfaces;
using Nacho.Music.Entities.Models;

namespace Nacho.Music.DAL.Repositories;

public class PlaylistRepository : IPlaylistRepository
{
    private readonly AppDbContext _context;

    public PlaylistRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<Playlist?> GetByIdAsync(Guid id) => throw new NotImplementedException();
    public Task<IEnumerable<Playlist>> GetByOwnerIdAsync(Guid ownerId) => throw new NotImplementedException();
    public Task<IEnumerable<Playlist>> GetAllAsync() => throw new NotImplementedException();
    public Task AddAsync(Playlist entity) => throw new NotImplementedException();
    public Task UpdateAsync(Playlist entity) => throw new NotImplementedException();
    public Task DeleteAsync(Guid id) => throw new NotImplementedException();
}
