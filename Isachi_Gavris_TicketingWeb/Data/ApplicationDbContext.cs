using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Isachi_Gavris_TicketingWeb.Models;

namespace Isachi_Gavris_TicketingWeb.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Category> Category { get; set; } = default!;
        public DbSet<Department> Department { get; set; } = default!;
        public DbSet<Technician> Technician { get; set; } = default!;
        public DbSet<Equipment> Equipment { get; set; } = default!;
        public DbSet<Ticket> Ticket { get; set; } = default!;
    }
}