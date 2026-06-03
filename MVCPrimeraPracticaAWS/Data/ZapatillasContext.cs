using Microsoft.EntityFrameworkCore;
using MVCPrimeraPracticaAWS.Models;

namespace MVCPrimeraPracticaAWS.Data
{
    public class ZapatillasContext: DbContext
    {
        public ZapatillasContext(DbContextOptions<ZapatillasContext> options) : base(options) { }

        public DbSet<Zapatilla> Zapatillas { get; set; }
    }
}
