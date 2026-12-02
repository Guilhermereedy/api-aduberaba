using AdUberaba.Api.Data;
using Aduberaba.Data.Entities;
using Aduberaba.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Aduberaba.Data.Repositories;

public sealed class UserRepository : IUsers
{
    private readonly AdUberabaContext _context;

    public UserRepository(AdUberabaContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<User>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await _context.Users
            .AsNoTracking()
            .OrderBy(user => user.LastName)
            .ThenBy(user => user.FirstName)
            .ToListAsync(cancellationToken);

    public Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        _context.Users.FirstOrDefaultAsync(user => user.Id == id, cancellationToken);

    public Task<User?> GetByCredentialAsync(
        string credential,
        CancellationToken cancellationToken = default)
    {
        var normalizedCredential = credential.Trim();
        return _context.Users.FirstOrDefaultAsync(
            user => user.Username == normalizedCredential || user.Email == normalizedCredential,
            cancellationToken);
    }

    public Task<User?> GetByEmailAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        var normalizedEmail = email.Trim();
        return _context.Users.FirstOrDefaultAsync(
            user => user.Email == normalizedEmail,
            cancellationToken);
    }

    public Task<bool> HasAnyAdminAsync(CancellationToken cancellationToken = default) =>
        _context.Users.AnyAsync(
            user => user.Role == "admin",
            cancellationToken);

    public Task AddAsync(User user, CancellationToken cancellationToken = default) =>
        _context.Users.AddAsync(user, cancellationToken).AsTask();

    public void Update(User user) => _context.Users.Update(user);

    public void Delete(User user) => _context.Users.Remove(user);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _context.SaveChangesAsync(cancellationToken);
}
