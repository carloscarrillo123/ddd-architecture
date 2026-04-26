namespace CleanArch.Domain.Entities;

public class User
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public string Username { get; private set; }
    public string Email { get; private set; }
    public string Phone { get; private set; }
    public string Website { get; private set; }

    private User() { Name = Username = Email = Phone = Website = string.Empty; }

    public static User Reconstitute(int id, string name, string username, string email, string phone, string website) =>
        new() { Id = id, Name = name, Username = username, Email = email, Phone = phone, Website = website };
}
