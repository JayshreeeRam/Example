using BankingApp.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BankingApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "BankUser,SuperAdmin")]
    public class ReportsController : ControllerBase
    {
        private readonly AppDbContext _ctx;
        public ReportsController(AppDbContext ctx) { _ctx = ctx; }

        [HttpGet("transactions")]
        public async Task<IActionResult> TransactionsReport(DateTime? from, DateTime? to)
        {
            // Example simple report: payments filtered by date
            var q = _ctx.Payments.AsQueryable();
            if (from.HasValue) q = q.Where(p => p.CreatedAt >= from.Value);
            if (to.HasValue) q = q.Where(p => p.CreatedAt <= to.Value);
            var list = await q.ToListAsync();
            // Convert to PDF/Excel in real app. For now return JSON
            return Ok(new { count = list.Count, results = list });
        }
    }
}
