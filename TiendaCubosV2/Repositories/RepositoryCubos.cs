using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using TiendaCubosV2.Data;
using TiendaCubosV2.Models;
using static System.Net.Mime.MediaTypeNames;

namespace TiendaCubosV2.Repositories
{
    public class RepositoryCubos
    {
        private CubosContext context;
        public RepositoryCubos(CubosContext context)
        {
            this.context = context;
        }

        public async Task<List<Cubo>> GetCubosAsync()
        {
            return await this.context.Cubos.ToListAsync();
        }
        public async Task<Cubo> FindCubo (int idCubo)
        {
            return await this.context.Cubos.Where(z => z.IdCubo == idCubo).FirstOrDefaultAsync();
        }
        public async Task CreateCuboAsync(int idCubo,string nombre, string modelo, string marca, string imagen,int precio)
        {
            string sql = "insert into cubos values(@idcubo,@nombre, @modelo,@marca,@imagen,@precio)";
            SqlParameter pamId = new SqlParameter("@idcubo", idCubo);
            SqlParameter pamNom = new SqlParameter("@nombre", nombre);
            SqlParameter pamMod = new SqlParameter("@modelo", modelo);
            SqlParameter pamMarca = new SqlParameter("@marca", marca);
            SqlParameter pamImagen = new SqlParameter("@imagen", imagen);
            SqlParameter pamPrecio = new SqlParameter("@precio", precio);

            await this.context.Database.ExecuteSqlRawAsync(sql, pamId, pamNom, pamMod, pamMarca, pamImagen, pamPrecio);
        }
        public async Task UpdateCuboAsync (int idCubo, string nombre, string modelo, string marca, int precio)
        {
            string sql = "update  cubos set nombre=@nombre, modelo=@modelo,marca=@marca,precio=@precio where @idcubo=@idcubo";
            SqlParameter pamId = new SqlParameter("@idcubo", idCubo);
            SqlParameter pamNom = new SqlParameter("@nombre", nombre);
            SqlParameter pamMod = new SqlParameter("@modelo", modelo);
            SqlParameter pamMarca = new SqlParameter("@marca", marca);
            SqlParameter pamPrecio = new SqlParameter("@precio", precio);

            await this.context.Database.ExecuteSqlRawAsync(sql, pamId, pamNom, pamMod, pamMarca, pamPrecio);
        }
        public async Task <List<Cubo>> GetCubosSessionAsync (List<int> idsCubos)
        {
            var consulta = from datos in this.context.Cubos
                           where idsCubos.Contains(datos.IdCubo)
                           select datos;
            var cubosDb = await consulta.ToListAsync();
            List<Cubo> listaCubos = new List<Cubo>();
            foreach (int id in idsCubos)
            {
                Cubo c = cubosDb.FirstOrDefault(x => x.IdCubo == id);
                if(c != null)
                {
                    listaCubos.Add(c);
                }
            }
            return listaCubos;
        }
        public int GetMaxId()
        {
            var consulta = from datos in this.context.Compras
                           select datos;
            if (this.context.Compras.Any())
            {
                return this.context.Compras.Max(z => z.IdCompra);

            }
            else
            {
                return 0; 
            }
        }
        public async Task InsertCompra(List<Cubo> cubos)
        {
            int nuevoIdCompra = GetMaxId() + 1;
            DateTime fechaActual = DateTime.Now;
            

            foreach (var item in cubos.DistinctBy(c => c.IdCubo))
            {
                Compra compra = new Compra
                {
                    IdCompra = nuevoIdCompra, 
                    IdCubo = item.IdCubo,
                    Precio = item.Precio,
                    Cantidad = cubos.Count(z => z.IdCubo == item.IdCubo),
                    Fecha = fechaActual
                };

                this.context.Compras.Add(compra);
            }
            await this.context.SaveChangesAsync();
        }
        public async Task <List<Compra>> GetPedidosAsync()
        {
            return await this.context.Compras.ToListAsync();

        }
    }
}
