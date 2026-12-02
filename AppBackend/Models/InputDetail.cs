namespace AppBackend.Models;

public class InputDetail : BaseEntity
{
    public int InputId { get; set; }
    public Input Input { get; set; } = null!;

    public int ArticleEntityId { get; set; }
    public ArticleEntity ArticleEntity { get; set; } = null!;

    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }

    // Relación 1:1 con Balances
    public Balance? Balance { get; set; }
}