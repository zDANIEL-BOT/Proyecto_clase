namespace AppBackend.Models;

public class Input : BaseEntity
{
    public int SupplierId { get; set; }
    public Supplier Supplier { get; set; } = null!;
    public int EntityId { get; set; }
    public Entity Entity { get; set; } = null!;

    public DateTime PurchaseDate { get; set; }
    public decimal TotalPrice { get; set; }

    // Relaciones 1:N con otras tablas
    public ICollection<InputDetail> InputDetails { get; set; } = new List<InputDetail>();
}