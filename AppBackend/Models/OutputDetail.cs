namespace AppBackend.Models;

public class OutputDetail : BaseEntity
{
    public int OutputId { get; set; }
    public Output Output { get; set; } = null!;
    public int BalanceId { get; set; }
    public Balance Balance { get; set; } = null!;

    public int Quantity { get; set; }
    public DateTime PurchaseDate { get; set; }
}