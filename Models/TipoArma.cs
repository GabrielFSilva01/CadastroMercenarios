using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CadastroMercenarios.Models
{
    [Table("TipoArma")]
    public class TipoArma
    {
        [Display(Name = "ID")]
        [Required(ErrorMessage = "Campo ID obrigatório")]
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdTipoArma { get; set; }
        [Required(ErrorMessage = "Campo Descrição obrigatório")]
        [MaxLength(100, ErrorMessage = "Campo excede 100 caracteres"), MinLength(20)]
        public string DescricaoTipoArma { get; set; }
        [Required(ErrorMessage = "Campo Quantidade obrigatório")]
        public int QuantidadeArmas { get; set; }
    }
}
