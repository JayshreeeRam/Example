using BankingApp.Data;
using BankingApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BankingApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "ClientUser,BankUser,SuperAdmin")]
    public class BeneficiariesController : ControllerBase
    {
        private readonly AppDbContext _ctx;
        public BeneficiariesController(AppDbContext ctx) { _ctx = ctx; }

        
        [HttpGet("client/{clientId}")]
        public async Task<IActionResult> GetForClient(int clientId)
        {
            var list = await _ctx.Beneficiaries
                .Where(b => b.ClientId == clientId)
                .ToListAsync();

            if (list == null || list.Count == 0)
                return NotFound(new { message = "No beneficiaries found for this client." });

            return Ok(list);
        }

       
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var beneficiary = await _ctx.Beneficiaries.FindAsync(id);
            if (beneficiary == null)
                return NotFound(new { message = $"Beneficiary with ID {id} not found." });

            return Ok(beneficiary);
        }

       
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] Beneficiary b)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _ctx.Beneficiaries.Add(b);
            await _ctx.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = b.BeneficiaryId }, b);
        }

     
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Beneficiary b)
        {
            if (id != b.BeneficiaryId)
                return BadRequest(new { message = "Beneficiary ID mismatch." });

            if (!await _ctx.Beneficiaries.AnyAsync(x => x.BeneficiaryId == id))
                return NotFound(new { message = $"Beneficiary with ID {id} not found." });

            _ctx.Entry(b).State = EntityState.Modified;
            await _ctx.SaveChangesAsync();

            return NoContent(); // 204
        }

        
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var beneficiary = await _ctx.Beneficiaries.FindAsync(id);
            if (beneficiary == null)
                return NotFound(new { message = $"Beneficiary with ID {id} not found." });

            _ctx.Beneficiaries.Remove(beneficiary);
            await _ctx.SaveChangesAsync();

            return Ok(new { message = "Beneficiary deleted successfully." });
        }
    }
}
