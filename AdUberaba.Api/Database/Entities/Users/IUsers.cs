using Aduberaba.Data.Entities;

namespace Aduberaba.Data.Interfaces;

public interface IUsers
{
    Task<IReadOnlyList<User>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<User?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<User?> GetByCredentialAsync(
        string credential,
        CancellationToken cancellationToken = default);

    Task<User?> GetByEmailAsync(
        string email,
        CancellationToken cancellationToken = default);

    Task<bool> HasAnyAdminAsync(
        CancellationToken cancellationToken = default);

    Task AddAsync(
        User user,
        CancellationToken cancellationToken = default);

    void Update(User user);

    void Delete(User user);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}