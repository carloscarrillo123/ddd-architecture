using System.Net.Http.Json;
using CleanArch.Domain.Entities;
using CleanArch.Domain.Interfaces;
using CleanArch.Infrastructure.ExternalServices;

namespace CleanArch.Infrastructure.Repositories;

public class JsonPlaceholderPostRepository(HttpClient httpClient) : IPostRepository
{
    public async Task<IEnumerable<Post>> GetAllAsync(CancellationToken ct = default)
    {
        var posts = await httpClient.GetFromJsonAsync<List<JsonPost>>("posts", ct) ?? [];
        return posts.Select(ToEntity);
    }

    public async Task<Post?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        try
        {
            var post = await httpClient.GetFromJsonAsync<JsonPost>($"posts/{id}", ct);
            return post is null ? null : ToEntity(post);
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }

    public async Task<IEnumerable<Post>> GetByUserIdAsync(int userId, CancellationToken ct = default)
    {
        var posts = await httpClient.GetFromJsonAsync<List<JsonPost>>($"posts?userId={userId}", ct) ?? [];
        return posts.Select(ToEntity);
    }

    public async Task<Post> CreateAsync(Post post, CancellationToken ct = default)
    {
        var payload = new { userId = post.UserId, title = post.Title, body = post.Body };
        var response = await httpClient.PostAsJsonAsync("posts", payload, ct);
        response.EnsureSuccessStatusCode();
        var created = await response.Content.ReadFromJsonAsync<JsonPost>(ct);
        return ToEntity(created!);
    }

    private static Post ToEntity(JsonPost p) =>
        Post.Reconstitute(p.Id, p.UserId, p.Title, p.Body);
}
