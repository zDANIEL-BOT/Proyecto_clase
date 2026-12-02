namespace AppBackend.Models;

public class Output : BaseEntity
{
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;
    public int EntityId { get; set; }
    public Entity Entity { get; set; } = null!;

    public DateTime PurchaseDate { get; set; }
    public decimal TotalPrice { get; set; }

    // Relacion 1:N con otras tablas
    public ICollection<OutputDetail> OutputDetails { get; set; } = new List<OutputDetail>();
}