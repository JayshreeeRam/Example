using BankingApp.Data;
using BankingApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BankingApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "ClientUser")]
    public class SalaryController : ControllerBase
    {
        private readonly AppDbContext _ctx;
        public SalaryController(AppDbContext ctx) { _ctx = ctx; }

        // process single employee payment
        [HttpPost("pay/{employeeId}")]
        public async Task<IActionResult> Pay(int employeeId, [FromBody] decimal amount)
        {
            var emp = await _ctx.Employees.FindAsync(employeeId);
            if (emp == null) return NotFound();
            var record = new SalaryDisbursement
            {
                EmployeeId = employeeId,
                Amount = amount,
                Date = DateTime.UtcNow,
                BatchId = null
            };
            _ctx.SalaryDisbursements.Add(record);
            await _ctx.SaveChangesAsync();
            // call payment gateway...
            return Ok(record);
        }

        // batch processing
        [HttpPost("batch")]
        public async Task<IActionResult> BatchPay([FromBody] BatchSalaryRequest request)
        {
            var batchId = Guid.NewGuid().ToString();
            var created = new List<SalaryDisbursement>();

            foreach (var item in request.Items)
            {
                var rec = new SalaryDisbursement
                {
                    EmployeeId = item.EmployeeId,
                    Amount = item.Amount,
                    Date = DateTime.UtcNow,
                    BatchId = batchId
                };
                created.Add(rec);
                _ctx.SalaryDisbursements.Add(rec);
            }
            await _ctx.SaveChangesAsync();
            // call bulk payment gateway...
            return Ok(new { batchId, count = created.Count });
        }

        public record BatchSalaryRequest(List<SalaryItem> Items);
        public record SalaryItem(int EmployeeId, decimal Amount);
    }
}
