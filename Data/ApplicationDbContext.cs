using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using EventApp.Models;

namespace EventApp.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
    {
        public DbSet<EventApp.Models.Events> Events { get; set; } = default!;

        public DbSet<Registration> Registrations { get; set; } = default!;

    }
}
