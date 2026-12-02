namespace AppBackend.Models;

public class Supplier : BaseEntity
{
    public string Nit { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Email { get; set; }

    // Relaciones 1:N con otras tablas
    public ICollection<Input> Inputs { get; set; } = new List<Input>();
}