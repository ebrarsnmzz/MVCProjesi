using Microsoft.AspNetCore.Identity;

namespace MVCProjesi.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string Ad { get; set; }

        public string Soyad { get; set; }

        public string OnayDurumu { get; set; } = "Beklemede";
    }
}