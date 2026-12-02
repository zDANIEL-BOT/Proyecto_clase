namespace AppBackend.Models;

public class Customer : BaseEntity
{
    public int PersonId { get; set; }
    public Person Person { get; set; } = null!;

    public string Nit { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;

    // Relaciones con otras tablas
    public ICollection<Output> Outputs { get; set; } = new List<Output>();
}