using CleanArch.Application.DTOs;
using CleanArch.Application.Interfaces;
using CleanArch.Domain.Entities;
using CleanArch.Domain.Interfaces;

namespace CleanArch.Application.Services;

public class PostService(IPostRepository repository) : IPostService
{
    public async Task<IEnumerable<PostDto>> GetAllAsync(CancellationToken ct = default)
    {
        var posts = await repository.GetAllAsync(ct);
        return posts.Select(ToDto);
    }

    public async Task<PostDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var post = await repository.GetByIdAsync(id, ct);
        return post is null ? null : ToDto(post);
    }

    public async Task<IEnumerable<PostDto>> GetByUserIdAsync(int userId, CancellationToken ct = default)
    {
        var posts = await repository.GetByUserIdAsync(userId, ct);
        return posts.Select(ToDto);
    }

    public async Task<PostDto> CreateAsync(CreatePostDto dto, CancellationToken ct = default)
    {
        var post = Post.Create(dto.UserId, dto.Title, dto.Body);
        var created = await repository.CreateAsync(post, ct);
        return ToDto(created);
    }

    private static PostDto ToDto(Post p) => new(p.Id, p.UserId, p.Title, p.Body);
}
