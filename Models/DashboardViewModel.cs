using MVCProjesi.Models;

namespace MVCProjesi.Models
{
    public class DashboardViewModel
    {
        public int ToplamAracSayisi { get; set; }

        public int ToplamAracTuruSayisi { get; set; }

        public int ToplamBelgeSayisi { get; set; }

        public List<Arac> SonEklenenAraclar { get; set; }
    }
}