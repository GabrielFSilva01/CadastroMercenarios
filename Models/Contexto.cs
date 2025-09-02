using Microsoft.EntityFrameworkCore;

namespace CadastroMercenarios.Models
{
    public class Contexto : DbContext
    {
        public Contexto(DbContextOptions<Contexto> options) : base(options)
        {
        }

       

    }
}
