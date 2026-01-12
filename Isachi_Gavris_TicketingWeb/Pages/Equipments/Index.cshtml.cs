using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Isachi_Gavris_TicketingWeb.Data;
using Isachi_Gavris_TicketingWeb.Models;

namespace Isachi_Gavris_TicketingWeb.Pages.Equipments
{
    public class IndexModel : PageModel
    {
        private readonly Isachi_Gavris_TicketingWeb.Data.ApplicationDbContext _context;

        public IndexModel(Isachi_Gavris_TicketingWeb.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Equipment> Equipment { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Equipment = await _context.Equipment
                .Include(e => e.Department).ToListAsync();
        }
    }
}
