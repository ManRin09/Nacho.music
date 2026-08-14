using Nacho.Music.DAL.Data;
using Nacho.Music.DAL.Interfaces;
using Nacho.Music.Entities.Models;

namespace Nacho.Music.DAL.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<User?> GetByIdAsync(Guid id) => throw new NotImplementedException();
    public Task<User?> GetByEmailAsync(string email) => throw new NotImplementedException();
    public Task<IEnumerable<User>> GetAllAsync() => throw new NotImplementedException();
    public Task AddAsync(User entity) => throw new NotImplementedException();
    public Task UpdateAsync(User entity) => throw new NotImplementedException();
    public Task DeleteAsync(Guid id) => throw new NotImplementedException();
}
