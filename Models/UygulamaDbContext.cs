using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace MVCProjesi.Models
{
    public class UygulamaDbContext : IdentityDbContext<ApplicationUser, IdentityRole, string>
    {
        public UygulamaDbContext(DbContextOptions<UygulamaDbContext> options) : base(options)
        {
        }

        public DbSet<Arac> Araclar { get; set; }

        public DbSet<AracTuru> AracTurleri { get; set; }

        public DbSet<StatusLookup> StatusLookups { get; set; }

        public DbSet<Belge> Belgeler { get; set; }
    }
}