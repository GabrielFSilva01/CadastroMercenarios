using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CadastroMercenarios.Models
{
    [Table("Missao")]
    public class Missao
    {
        [Display(Name = "ID da missão")]
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Required(ErrorMessage ="Campo ID obrigatório")]
        public int IdMissao { get; set; }
        [MaxLength(100), MinLength(5)]
        [Required(ErrorMessage = "Campo Nome da missão obrigatório")]
        [Display(Name = "Nome da missão")]
        public string NomeMissao { get; set; }
        [ MaxLength(50), MinLength(10)]
        List<Missao> ListaMissoes { get; set; }= new List<Missao>();
        [ MaxLength(100), MinLength(5)]
        [Display(Name = "Local da missão")]
        [Required(ErrorMessage = "Campo Local da missão obrigatório")]
        public string LocalMissao { get; set; }
        [MaxLength(500), MinLength(20)]
        [Display(Name = "Descrição da missão")]
        [Required(ErrorMessage = "Campo Descrição da missão obrigatório")]
        public string DescricaoMissao { get; set; }
        [Display(Name ="Data da missão")]
        [Required(ErrorMessage = "Campo Data da missão obrigatório")]
        public DateTime DataMissao { get; set; }
        [DisplayFormat(DataFormatString = "{0:C2}",ApplyFormatInEditMode =false)]
        [Display(Name = "Recompensa da missão")]
        [Required(ErrorMessage = "Campo Recompensa da missão obrigatório")]
        public string RecompensaMissao { get; set; }
        [ MaxLength(30), MinLength(3)]
        [Required(ErrorMessage = "Campo Gravidade da missão obrigatório")]
        [Display(Name = "Gravidade da missão")]
        public string GravidadeMissao { get; set; }
    }
}
