using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CadastroMercenarios.Models
{
    [Table("Armas")]
    public class Armas
    {
        [Display(Name = "ID da Arma")]
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdArma { get; set; }
        [Display(Name = "Descrição da Arma")]
        public string DescricaoArma { get; set; }
        [Display(Name = "Tipo de Arma")]
        List<Armas> ListaArmas { get; set; } = new List<Armas>();
        public string tipoArma { get; set; }
    }
}
