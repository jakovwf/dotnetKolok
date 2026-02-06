using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace webProg.Models
{
    [Table("Bibliotejka")]
    public class Biblioteka
    {
        [Key]
        public int Id {get;set;}

        [Required]
        public string? ime {get;set;}
        
        [Required]
        public string? adresa {get;set;}
        
        
        [Required]
        public string? email {get;set;}

        [Required]
        public List<Knjiga>? knjige {get;set;}

        [Required]
        public List<Izdavanje>? izdavanja {get;set;}

        
    }
}