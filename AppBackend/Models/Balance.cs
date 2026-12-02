namespace AppBackend.Models;

public class Balance : BaseEntity
{
    public int InputDetailId { get; set; }
    public InputDetail InputDetail { get; set; } = null!;

    public int Quantity { get; set; }

    // Relacion 1:N con OutputDetail
    public ICollection<OutputDetail>? OutputDetails { get; set; } = new List<OutputDetail>();
}