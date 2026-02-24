using Microsoft.EntityFrameworkCore;
using TrueRate.UserService.Application.Interfaces.Repositories;
using TrueRate.UserService.Domain.Entities;
using TrueRate.UserService.Infrastructure.Persistence;

namespace TrueRate.UserService.Infrastructure.Repositories;
public class UserRepository : IUserRepository
{
    private readonly UserDBContext _db;
    public UserRepository(UserDBContext db) => _db = db;

    public async Task<User?> GetByEmailAsync(string email, CancellationToken ct) =>
       await _db.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Email == email, ct);

    public async Task<User?> GetByIdAsync(int id, CancellationToken ct) =>
       await _db.Users.FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task AddAsync(User user, CancellationToken ct) => await _db.Users.AddAsync(user, ct);

    public async Task<bool> EmailExistsAsync(string email, CancellationToken ct) =>
       await _db.Users.AnyAsync(x => x.Email == email, ct);

    public async Task SaveChangesAsync(CancellationToken ct) => await _db.SaveChangesAsync(ct);
}
