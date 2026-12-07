namespace AppBackend.DTOs;

// REQUEST
public class BudgetLineCreateDto
{
    public int Id;
    public string Code;
    public string Name;
    public int? DependsOf;
    
}
public class BudgetLineUpdateDto
{
    
}

// RESPONSE
public record BudgetLineResponseDto
(
    int Id,
    string Code,
    string Name,
    int DependsOf,
    string Slug,
    string State,
    string CreatedAt,
    string? ParentBudgetLineName,
    IEnumerable<BudgetLineSummaryDto> SubBudgetLines
);
public record BudgetLineSummaryDto
(
    int Id,
    string Code,
    string Name,
    string Slug
);