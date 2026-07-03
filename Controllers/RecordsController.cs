using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SafeVaultAspNet.Data;

namespace SafeVaultAspNet.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RecordsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public RecordsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [Authorize]
        [HttpGet]
        public IActionResult GetRecords()
        {
            var username = User.Identity.Name;
            var records = _context.Records.Where(r => r.Owner == username).ToList();
            return Ok(records);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public IActionResult DeleteRecord(int id)
        {
            var record = _context.Records.Find(id);
            if (record == null) return NotFound();
            _context.Records.Remove(record);
            _context.SaveChanges();
            return Ok("Record deleted");
        }
    }
}
