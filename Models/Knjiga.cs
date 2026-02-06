using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace webProg.Models
{
    [Table("Knjiga")]
    public class Knjiga
    {
        [Key]
        public int id {get;set;}

        [Required]
        public string? Naslov {get;set;}

        [Required]
        public string? imeAutora {get;set;}

        [Required]

        public DateTime godinaIzd {get;set;}

        [Required]
        public string? nazivizdavaca {get;set;}

        [Required]
        public List<Izdavanje>? izdavanja {get;set;}


    }
}
