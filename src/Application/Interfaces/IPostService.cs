using CleanArch.Application.DTOs;

namespace CleanArch.Application.Interfaces;

public interface IPostService
{
    Task<IEnumerable<PostDto>> GetAllAsync(CancellationToken ct = default);
    Task<PostDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IEnumerable<PostDto>> GetByUserIdAsync(int userId, CancellationToken ct = default);
    Task<PostDto> CreateAsync(CreatePostDto dto, CancellationToken ct = default);
}
