using System.Net.Http.Json;
using CleanArch.Domain.Entities;
using CleanArch.Domain.Interfaces;
using CleanArch.Infrastructure.ExternalServices;

namespace CleanArch.Infrastructure.Repositories;

public class JsonPlaceholderUserRepository(HttpClient httpClient) : IUserRepository
{
    public async Task<IEnumerable<User>> GetAllAsync(CancellationToken ct = default)
    {
        var users = await httpClient.GetFromJsonAsync<List<JsonUser>>("users", ct) ?? [];
        return users.Select(ToEntity);
    }

    public async Task<User?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        try
        {
            var user = await httpClient.GetFromJsonAsync<JsonUser>($"users/{id}", ct);
            return user is null ? null : ToEntity(user);
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }

    private static User ToEntity(JsonUser u) =>
        User.Reconstitute(u.Id, u.Name, u.Username, u.Email, u.Phone, u.Website);
}
