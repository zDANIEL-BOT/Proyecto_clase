using System.ComponentModel.DataAnnotations;
using AppBackend.Enums;

namespace AppBackend.Models;

public class BudgetLine : BaseEntity
{
    public int Code { get; set; }
    public string Name { get; set; } = string.Empty;

    // Relacion recursiva
    public int? DependsOf { get; set; } // Id del padre
    public BudgetLine? ParentBudgetLine { get; set; } // Objeto padre  

    // Lista de hijos o sub partidas
    public ICollection<BudgetLine>? SubBudgetLines { get; set; } = new List<BudgetLine>();

    // Relación uno a muchos con Artículos
    public ICollection<Article>? Articles { get; set; } = new List<Article>();
}