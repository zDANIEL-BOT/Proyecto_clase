using AppBackend.Enums;

namespace AppBackend.Models;

public abstract class BaseEntity
{
    public int Id { get; set; }  
    public State State { get; set; }
    public string? Slug { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }
}