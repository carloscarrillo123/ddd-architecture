using CleanArch.Application.DTOs;
using CleanArch.Application.Interfaces;
using CleanArch.Domain.Interfaces;

namespace CleanArch.Application.Services;

public class UserService(IUserRepository repository) : IUserService
{
    public async Task<IEnumerable<UserDto>> GetAllAsync(CancellationToken ct = default)
    {
        var users = await repository.GetAllAsync(ct);
        return users.Select(u => new UserDto(u.Id, u.Name, u.Username, u.Email, u.Phone, u.Website));
    }

    public async Task<UserDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var user = await repository.GetByIdAsync(id, ct);
        return user is null ? null : new UserDto(user.Id, user.Name, user.Username, user.Email, user.Phone, user.Website);
    }
}
