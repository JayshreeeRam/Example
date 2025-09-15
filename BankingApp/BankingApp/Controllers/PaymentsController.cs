using BankingApp.Data;
using BankingApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BankingApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "ClientUser,BankUser")]
    public class PaymentsController : ControllerBase
    {
        private readonly AppDbContext _ctx;
        public PaymentsController(AppDbContext ctx) { _ctx = ctx; }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Payment p)
        {
            p.Status = "Pending";
            p.CreatedAt = DateTime.UtcNow;
            _ctx.Payments.Add(p);
            await _ctx.SaveChangesAsync();
            // Notify bank user / queue for approval - placeholder
            return CreatedAtAction(nameof(Get), new { id = p.PaymentId }, p);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var p = await _ctx.Payments.Include(x => x.Beneficiary).FirstOrDefaultAsync(x => x.PaymentId == id);
            if (p == null) return NotFound();
            return Ok(p);
        }

        [HttpPost("{id}/approve")]
        [Authorize(Roles = "BankUser,SuperAdmin")]
        public async Task<IActionResult> Approve(int id)
        {
            var p = await _ctx.Payments.FindAsync(id);
            if (p == null) return NotFound();
            p.Status = "Approved";
            await _ctx.SaveChangesAsync();
            // integrate with payment gateway here
            return Ok(p);
        }

        [HttpPost("{id}/reject")]
        [Authorize(Roles = "BankUser,SuperAdmin")]
        public async Task<IActionResult> Reject(int id, [FromBody] object? reason)
        {
            var p = await _ctx.Payments.FindAsync(id);
            if (p == null) return NotFound();
            p.Status = "Rejected";
            await _ctx.SaveChangesAsync();
            return Ok(p);
        }
    }
}
