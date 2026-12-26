using System.ComponentModel.DataAnnotations;

namespace MVCProjesi.Models
{
    public class Belge
    {
        public int Id { get; set; }

        public string DosyaAdi { get; set; }

        public string DosyaYolu { get; set; }

        public DateTime YuklemeTarihi { get; set; } = DateTime.Now;

        public string KullaniciId { get; set; }

        public ApplicationUser Kullanici { get; set; }
    }
}