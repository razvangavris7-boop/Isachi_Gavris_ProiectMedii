using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Isachi_Gavris_TicketingWeb.Data;
using Isachi_Gavris_TicketingWeb.Models;

namespace Isachi_Gavris_TicketingWeb.Pages.Tickets
{
    public class EditModel : PageModel
    {
        private readonly Isachi_Gavris_TicketingWeb.Data.ApplicationDbContext _context;

        public EditModel(Isachi_Gavris_TicketingWeb.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Ticket Ticket { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ticket = await _context.Ticket.FirstOrDefaultAsync(m => m.ID == id);
            if (ticket == null)
            {
                return NotFound();
            }
            Ticket = ticket;

            // Aici am modificat pentru a afisa Numele, nu ID-urile
            ViewData["CategoryID"] = new SelectList(_context.Category, "ID", "Name");
            ViewData["EquipmentID"] = new SelectList(_context.Equipment, "ID", "Name");
            ViewData["TechnicianID"] = new SelectList(_context.Technician, "ID", "FullName");
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                // Reincarcam listele si aici
                ViewData["CategoryID"] = new SelectList(_context.Category, "ID", "Name");
                ViewData["EquipmentID"] = new SelectList(_context.Equipment, "ID", "Name");
                ViewData["TechnicianID"] = new SelectList(_context.Technician, "ID", "FullName");
                return Page();
            }

            _context.Attach(Ticket).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TicketExists(Ticket.ID))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool TicketExists(int id)
        {
            return _context.Ticket.Any(e => e.ID == id);
        }
    }
}