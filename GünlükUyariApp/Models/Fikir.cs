using System.ComponentModel.DataAnnotations;

namespace GünlükUyariApp.Models
{
    public class Fikir
    {
        [Key]
        public int FikirId { get; set; }
        public string? Fikirad { get; set; }
        public string? FikirAciklama { get; set; }
    }
}
