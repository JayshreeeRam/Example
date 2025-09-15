using BankingApp.Data;
using BankingApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BankingApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DocumentsController : ControllerBase
    {
        private readonly AppDbContext _ctx;
        public DocumentsController(AppDbContext ctx) { _ctx = ctx; }

        [HttpPost("upload")]
        public async Task<IActionResult> Upload([FromBody] Document doc)
        {
            // In real app: accept file multipart, upload to Cloudinary, save URL
            _ctx.Documents.Add(doc);
            await _ctx.SaveChangesAsync();
            return Ok(doc);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var d = await _ctx.Documents.FindAsync(id);
            if (d == null) return NotFound();
            return Ok(d);
        }
    }
}
