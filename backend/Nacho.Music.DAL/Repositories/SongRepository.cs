using Nacho.Music.DAL.Data;
using Nacho.Music.DAL.Interfaces;
using Nacho.Music.Entities.Models;

namespace Nacho.Music.DAL.Repositories;

public class SongRepository : ISongRepository
{
    private readonly AppDbContext _context;

    public SongRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<Song?> GetByIdAsync(Guid id) => throw new NotImplementedException();
    public Task<IEnumerable<Song>> GetByPlaylistIdAsync(Guid playlistId) => throw new NotImplementedException();
    public Task AddAsync(Song entity) => throw new NotImplementedException();
    public Task UpdateAsync(Song entity) => throw new NotImplementedException();
    public Task DeleteAsync(Guid id) => throw new NotImplementedException();
}
