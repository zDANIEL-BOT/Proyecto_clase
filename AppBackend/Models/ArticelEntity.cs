namespace AppBackend.Models;

public class ArticleEntity : BaseEntity
{
    public int Stock { get; set; }
    public int ArticleId { get; set; }
    public Article Article { get; set; } = null!;
    public int EntityId { get; set; }
    public Entity Entity { get; set; } = null!;

    // Relaciones 1:N con otras tablas
    public ICollection<InputDetail> InputDetails { get; set; } = new List<InputDetail>();
}