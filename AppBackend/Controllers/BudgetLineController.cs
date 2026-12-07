using AppBackend.Data;
using AppBackend.DTOs;
using AppBackend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AppBackend.Controllers;
//http://localhost:5157/api/v1/BudgetLine
[ApiController]
[Route("api/v1/BudgetLine")]
public class BudgetLineController : ControllerBase
{
    private AppDbContext _context;
    public BudgetLineController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IEnumerable<BudgetLineResponseDto>> GetAll()
    {
        var data = await _context.BudgetLines
            .Where(bl => bl.State == Enums.State.enabled || bl.DeletedAt == null)
            .Select(bl => new BudgetLineResponseDto()
            {
                Id = bl.Id
            }).ToListAsync();
        return data;
    }

    [HttpGet("{id}")]
    public async Task<BudgetLine> FindById(int id) 
    {
        var budgetLine = await _context.BudgetLines.FirstOrDefaultAsync(bl => bl.Id == id);
        return budgetLine;
    }

    [HttpPatch("{id}")]
    public async Task<BudgetLine> Update(int id, BudgetLine budgetLine)
    {
        BudgetLine budgetLineUpdate = null;
        if(budgetLine.Id == id)
        {
            budgetLineUpdate = await _context.BudgetLines.FirstOrDefaultAsync(bl => bl.Id == id); 
        }
        if(budgetLineUpdate is not null)
        {
            budgetLine.Id = id;
            budgetLineUpdate.Code = budgetLine.Code;
            budgetLineUpdate.Name = budgetLine.Name;
            budgetLineUpdate.DependsOf = budgetLine.DependsOf;
            budgetLineUpdate.UpdatedAt = DateTime.Now;
            await _context.SaveChangesAsync();
            return budgetLineUpdate;
        } else
        {
            return budgetLineUpdate;
        }
    }

    [HttpPost]
    public async Task<BudgetLine> Create(BudgetLine budgetLine)
    {
        budgetLine.Slug = Guid.NewGuid().ToString();
        budgetLine.CreatedAt = DateTime.Now;
        budgetLine.State =  Enums.State.enabled;
        _context.BudgetLines.Add(budgetLine);
        await _context.SaveChangesAsync();
        return budgetLine;
    }
}