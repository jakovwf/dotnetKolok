using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace webProg.Models
{
    [Table("izdavanje")]
    public class Izdavanje
    {
        [Key] // <--- OVO SI ZABORAVIO (Svaka tabela mora imati Key)
        public int Id { get; set; }

        [Required]
        public DateTime datumIzdavanja { get; set; }

        [Required]
        public DateTime datumVracanja { get; set; }

        // --- Povezivanje sa Bibliotekom ---
        [ForeignKey("Biblioteka")]
        public int BibliotekaId { get; set; } // Ovo je strani ključ u bazi
        public Biblioteka? Biblioteka { get; set; } // Ovo je objekat za navigaciju

        // --- Povezivanje sa Knjigom ---
        [ForeignKey("Knjiga")]
        public int KnjigaId { get; set; } // Ovo je strani ključ u bazi
        public Knjiga? Knjiga { get; set; } // Ovo je objekat za navigaciju
    }
}