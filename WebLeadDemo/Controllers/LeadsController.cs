using Microsoft.AspNetCore.Mvc;
using WebLeadDemo.Data;
using WebLeadDemo.Models;

namespace WebLeadDemo.Controllers
{
    [ApiController]
    [Route("api/leads")]
    public class LeadsController : Controller
    {
        private readonly AppDbContext _context;

        public LeadsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetLeads()
        {
            return Ok(_context.Leads.ToList());
        }

        [HttpPost]
        public IActionResult CreateLead(Lead lead)
        {
            _context.Leads.Add(lead);
            _context.SaveChanges();
            return Ok(lead);
        }
    }
}
