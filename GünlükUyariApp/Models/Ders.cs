using System.ComponentModel.DataAnnotations;

namespace GünlükUyariApp.Models
{
    public class Ders
    {
        [Key]
        public int DersId { get; set; }
        public string? DersAd { get; set; }
        public string? DersAciklama { get; set; }
        public DateTime? date { get; set; }
    }
}
