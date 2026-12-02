using AppBackend.Enums;

namespace AppBackend.Models;

public class Person : BaseEntity
{
    public string Ci { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public Gender? Gender { get; set; }
    public string? Phone { get; set; }

    // Relaciones 1:N con otras tablas
    public User? User { get; set; }
    public Customer? Customer { get; set; }
}