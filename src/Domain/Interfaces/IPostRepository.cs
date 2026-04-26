using CleanArch.Domain.Entities;

namespace CleanArch.Domain.Interfaces;

public interface IPostRepository
{
    Task<IEnumerable<Post>> GetAllAsync(CancellationToken ct = default);
    Task<Post?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IEnumerable<Post>> GetByUserIdAsync(int userId, CancellationToken ct = default);
    Task<Post> CreateAsync(Post post, CancellationToken ct = default);
}
