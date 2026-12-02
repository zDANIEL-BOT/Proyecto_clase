namespace AppBackend.Models;

public class Entity : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; } = string.Empty;
    public int ContactNumber { get; set; }
    public string? Address { get; set; } = string.Empty;

    // Relaciones de 1:N con otras tablas
    public ICollection<ArticleEntity> ArticleEntities { get; set; } = new List<ArticleEntity>();
    public ICollection<User> Users { get; set; } = new List<User>();
    public ICollection<Input> Inputs { get; set; } = new List<Input>();
    public ICollection<Output> Outputs { get; set; } = new List<Output>();
}