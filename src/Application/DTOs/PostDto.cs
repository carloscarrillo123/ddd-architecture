namespace CleanArch.Application.DTOs;

public record PostDto(int Id, int UserId, string Title, string Body);

public record CreatePostDto(int UserId, string Title, string Body);
