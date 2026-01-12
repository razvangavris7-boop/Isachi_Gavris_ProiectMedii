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

namespace Isachi_Gavris_TicketingWeb.Pages.Technicians
{
    public class EditModel : PageModel
    {
        private readonly Isachi_Gavris_TicketingWeb.Data.ApplicationDbContext _context;

        public EditModel(Isachi_Gavris_TicketingWeb.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Technician Technician { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var technician =  await _context.Technician.FirstOrDefaultAsync(m => m.ID == id);
            if (technician == null)
            {
                return NotFound();
            }
            Technician = technician;
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Attach(Technician).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TechnicianExists(Technician.ID))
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

        private bool TechnicianExists(int id)
        {
            return _context.Technician.Any(e => e.ID == id);
        }
    }
}
