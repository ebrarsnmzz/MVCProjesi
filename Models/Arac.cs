using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MVCProjesi.Models
{
    public class Arac
    {
        [Key]
        public int AracId { get; set; }

        public string Marka { get; set; }

        public string Model { get; set; }

        public string Plaka { get; set; }

        public int AracTuruId { get; set; }

        public AracTuru AracTuru { get; set; }

        public int? StatusId { get; set; }

        [ForeignKey(nameof(StatusId))]
        public StatusLookup? StatusLookup { get; set; }

        // Geçici silme özelliği
        public bool IsDeleted { get; set; } = false;
    }
}