using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CadastroMercenarios.Models
{
    [Table("Equipamentos")]
    public class Equipamentos
    {
        [Display(Name = "ID do equipamento")]
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdEquipamento { get; set; }
        [Display(Name = "Descrição do equipamento")]
        public string DescricaoEquipamento { get; set; }
        [Required]
        [Display(Name = "Quantidade de equipamentos")]
        public int QntEquip { get; set; }
        [Required, MaxLength(50), MinLength(3)]
        [Display(Name = "Tipo de equipamento")]
        List<Equipamentos> ListaEquipamentos { get; set; } = new List<Equipamentos>();
        public  string TipoEquipamento { get; set; }
    }
}
