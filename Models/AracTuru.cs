using System.ComponentModel.DataAnnotations;

namespace MVCProjesi.Models
{
    public class AracTuru
    {
        [Key]
        public int AracTuruId { get; set; }

        public string AracTuruAdi { get; set; }
    }
}