using CleanArch.Domain.Interfaces;
using CleanArch.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace CleanArch.Infrastructure;

public static class DependencyInjection
{
    private const string JsonPlaceholderBaseUrl = "https://jsonplaceholder.typicode.com/";

    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddHttpClient<IPostRepository, JsonPlaceholderPostRepository>(client =>
            client.BaseAddress = new Uri(JsonPlaceholderBaseUrl));

        services.AddHttpClient<IUserRepository, JsonPlaceholderUserRepository>(client =>
            client.BaseAddress = new Uri(JsonPlaceholderBaseUrl));

        return services;
    }
}
