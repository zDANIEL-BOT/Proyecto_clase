namespace AppBackend.Models;

public class User : BaseEntity
{
    public int EntityId { get; set; }
    public Entity Entity { get; set; } = null!;
    public int PersonId { get; set; }
    public Person Person { get; set; } = null!;

    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}