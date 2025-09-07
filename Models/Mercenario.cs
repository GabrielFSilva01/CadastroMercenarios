using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CadastroMercenarios.Models
{
    [Table("Mercenario")]
    public class Mercenario
    {
        [Display(Name = "ID do mercenário")]
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdMerc { get; set; }
        [Required, MaxLength(3),MinLength(2)]
        [Display(Name = "Altura ")]
        public float AltMerc { get; set; }
        [Display(Name = "Peso ")]
        [Required]
        public float PesoMerc { get; set; }
        [Required]
        [Display(Name = "Nacionalidade ")]
        public string Nacionalidade  { get; set; }
        [Required]
        [Display(Name = "Nome do mercenário ")]
        public string NomeMerc { get; set; }
        [Display(Name = "Estilo de Luta ")]
       List<Mercenario> ListaMercenarios { get; set; } = new List<Mercenario>();
        public string EstiloLuta  { get; set; }
        [Display(Name = "Perícia com Armas ")]
        public string PericiaArmas { get; set; }


    }
}
