using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Isachi_Gavris_TicketingWeb.Data;
using Isachi_Gavris_TicketingWeb.Models;

namespace Isachi_Gavris_TicketingWeb.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TicketsApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public TicketsApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/TicketsApi
        // Aceasta metoda va fi apelata de mobil pentru a lua lista de tichete
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Ticket>>> GetTicket()
        {
            // Includem si datele despre Tehnician si Echipament, nu doar ID-urile
            return await _context.Ticket
                .Include(t => t.Technician)
                .Include(t => t.Equipment)
                .Include(t => t.Category)
                .ToListAsync();
        }

        // GET: api/TicketsApi/5
        // Luam un singur tichet dupa ID
        [HttpGet("{id}")]
        public async Task<ActionResult<Ticket>> GetTicket(int id)
        {
            var ticket = await _context.Ticket
                .Include(t => t.Technician)
                .Include(t => t.Equipment)
                .Include(t => t.Category)
                .FirstOrDefaultAsync(t => t.ID == id);

            if (ticket == null)
            {
                return NotFound();
            }

            return ticket;
        }

        // POST: api/TicketsApi
        // Adaugam un tichet nou din aplicatia mobila
        [HttpPost]
        public async Task<ActionResult<Ticket>> PostTicket(Ticket ticket)
        {
            _context.Ticket.Add(ticket);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetTicket", new { id = ticket.ID }, ticket);
        }

        // DELETE: api/TicketsApi/5
        // Stergem un tichet
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTicket(int id)
        {
            var ticket = await _context.Ticket.FindAsync(id);
            if (ticket == null)
            {
                return NotFound();
            }

            _context.Ticket.Remove(ticket);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}