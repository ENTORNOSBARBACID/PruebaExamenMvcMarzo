using Microsoft.EntityFrameworkCore;
using PruebaExamenMvcMarzo.Data;
using PruebaExamenMvcMarzo.Models;

namespace PruebaExamenMvcMarzo.Repositories
{
    public class RepositoryCubos
    {
        HospitalContext context;
        public RepositoryCubos(HospitalContext context)
        {
            this.context = context;
        }

        public async Task<List<Cubo>> LoadCubosAsync()
        {
            var consulta = from datos in this.context.Cubos
                           select datos;
            return await consulta.ToListAsync();
        }
        public async Task<Cubo> FindCuboAsync(int id)
        {
            var consulta = from datos in this.context.Cubos
                           where datos.IdCubo == id
                           select datos;
            return await consulta.FirstOrDefaultAsync();
        }
        public async Task<CuboCarrito> FindCuboCarritoAsync(int id)
        {
            var consulta = from datos in this.context.Cubos
                           where datos.IdCubo == id
                           select datos;
            Cubo cubo = await consulta.FirstOrDefaultAsync();
            CuboCarrito cuboCarrito = new CuboCarrito
            {
                IdCubo = cubo.IdCubo,
                Nombre = cubo.Nombre,
                Modelo = cubo.Modelo,
                Marca = cubo.Marca,
                Imagen = cubo.Imagen,
                Precio = cubo.Precio,
                Cantidad = 1
            };
            return cuboCarrito;
        }
        public async Task InsertCuboAsync(Cubo cubo)
        {
            this.context.Cubos.Add(cubo);
            await this.context.SaveChangesAsync();
        }
        public async Task UpdateCuboAsync(int id, string nombre, string modelo, string marca, string imagen, int precio)
        {
            Cubo cubo = await this.FindCuboAsync(id);
            if (cubo != null)
            {
                cubo.Nombre = nombre;
                cubo.Modelo = modelo;
                cubo.Marca = marca;
                cubo.Imagen = imagen;
                cubo.Precio = precio;
                this.context.Cubos.Update(cubo);
                await this.context.SaveChangesAsync();
            }

        }

        public async Task CompraCuboAsync(List<CuboCarrito> cubos)
        {

            List<Compra> nuevasCompras = new List<Compra>();
            foreach (CuboCarrito cubo in cubos)
            {
                Compra nuevaCompra = new Compra
                {
                    IdCubo = cubo.IdCubo,
                    Cantidad = cubo.Cantidad,
                    Precio = (cubo.Precio * cubo.Cantidad),
                    FechaPedido = DateTime.Now
                };

                nuevasCompras.Add(nuevaCompra);
            }

            await this.context.Compras.AddRangeAsync(nuevasCompras);
            await this.context.SaveChangesAsync();
        }
        public async Task<List<Compra>> GetComprasAsync()
        {
            var consulta = from datos in this.context.Compras
                           select datos;
            return await consulta.ToListAsync();

        }
    }

    }
