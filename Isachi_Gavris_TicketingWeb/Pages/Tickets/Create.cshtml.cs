using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Isachi_Gavris_TicketingWeb.Data;
using Isachi_Gavris_TicketingWeb.Models;

namespace Isachi_Gavris_TicketingWeb.Pages.Tickets
{
    public class CreateModel : PageModel
    {
        private readonly Isachi_Gavris_TicketingWeb.Data.ApplicationDbContext _context;

        public CreateModel(Isachi_Gavris_TicketingWeb.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            // Aici am schimbat parametrii: alegem ID-ul, dar afisam "Name" sau "FullName"
            ViewData["CategoryID"] = new SelectList(_context.Category, "ID", "Name");
            ViewData["EquipmentID"] = new SelectList(_context.Equipment, "ID", "Name");
            ViewData["TechnicianID"] = new SelectList(_context.Technician, "ID", "FullName");
            return Page();
        }

        [BindProperty]
        public Ticket Ticket { get; set; } = default!;

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                // Reincarcam listele in caz de eroare, ca sa nu dispara optiunile
                ViewData["CategoryID"] = new SelectList(_context.Category, "ID", "Name");
                ViewData["EquipmentID"] = new SelectList(_context.Equipment, "ID", "Name");
                ViewData["TechnicianID"] = new SelectList(_context.Technician, "ID", "FullName");
                return Page();
            }

            _context.Ticket.Add(Ticket);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}