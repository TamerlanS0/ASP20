using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project.Data;
using Project.DTOs;
using Project.Entities;
using Microsoft.AspNetCore.Authorization;

namespace Project.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class InvoicesController : ControllerBase
{
    private readonly AppDbContext _context;
    public InvoicesController(AppDbContext context) => _context = context;

    [HttpPatch("{id}/submit")]
    public async Task<IActionResult> SubmitForApproval(Guid id)
    {
        var inv = await _context.Invoices.FindAsync(id);
        if (inv == null) return NotFound();
        inv.Status = InvoiceStatus.PendingApproval;
        await _context.SaveChangesAsync();
        return Ok("Tesdiq ucun admine gonderildi");
    }

    [Authorize(Roles = "Admin")]
    [HttpPatch("{id}/approve")]
    public async Task<IActionResult> Approve(Guid id, AdminApprovalDto dto)
    {
        var inv = await _context.Invoices.FindAsync(id);
        if (inv == null) return NotFound();

        inv.Status = dto.IsApproved ? InvoiceStatus.Approved : InvoiceStatus.Rejected;
        inv.Comment = $"Admin qeydi: {dto.AdminNote}";
        inv.UpdatedAt = DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync();
        return Ok($"invoys statusu {inv.Status} oldu.");
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] QueryParameters param)
    {
        var query = _context.Invoices.Include(i => i.Rows).Where(i => i.DeletedAt == null).AsQueryable();

        if (!string.IsNullOrEmpty(param.OrderBy))
        {
            query = param.OrderBy.ToLower() switch
            {
                "sum_desc" => query.OrderByDescending(i => i.TotalSum),
                _ => query.OrderByDescending(i => i.CreatedAt)
            };
        }

        var data = await query.Skip((param.PageNumber - 1) * param.PageSize).Take(param.PageSize).ToListAsync();
        return Ok(data);
    }
}