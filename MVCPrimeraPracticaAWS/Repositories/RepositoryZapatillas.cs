using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MVCPrimeraPracticaAWS.Data;
using MVCPrimeraPracticaAWS.Models;

namespace MVCPrimeraPracticaAWS.Repositories
{
    public class RepositoryZapatillas
    {
        private ZapatillasContext context;

        public RepositoryZapatillas(ZapatillasContext con)
        {
            this.context = con;
        }

        public async Task<List<Zapatilla>> GetZapatillasAsync()
        {
            return await this.context.Zapatillas.ToListAsync();
        }

        public async Task<int> GetMaxIdAsync()
        {
            return await this.context.Zapatillas.MaxAsync(x => x.IdProducto);
        }

        public async Task CreateZapatillaAsync(Zapatilla zapatilla)
        {
            Zapatilla z = new Zapatilla();
            z.IdProducto = await this.GetMaxIdAsync() + 1;
            z.Nombre = zapatilla.Nombre;
            z.Descripcion = zapatilla.Descripcion;
            z.Imagen = zapatilla.Imagen;

            await this.context.Zapatillas.AddAsync(z);
            await this.context.SaveChangesAsync();
        }
    }
}
