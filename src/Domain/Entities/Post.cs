namespace CleanArch.Domain.Entities;

public class Post
{
    public int Id { get; private set; }
    public int UserId { get; private set; }
    public string Title { get; private set; }
    public string Body { get; private set; }

    private Post() { Title = string.Empty; Body = string.Empty; }

    public static Post Create(int userId, string title, string body)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentException.ThrowIfNullOrWhiteSpace(body);

        return new Post { UserId = userId, Title = title, Body = body };
    }

    public static Post Reconstitute(int id, int userId, string title, string body) =>
        new() { Id = id, UserId = userId, Title = title, Body = body };
}
