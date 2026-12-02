using AppBackend.Enums;

namespace AppBackend.Models;

public class Article : BaseEntity
{
    public string? Name { get; set; }
    public string? Description { get; set; }
    public int BudgetLineId { get; set; }
    public BudgetLine? BudgetLine { get; set; }

    // Relacion 1:N con ArticleEntity
    public ICollection<ArticleEntity> ArticleEntities { get; set; } = new List<ArticleEntity>();
}