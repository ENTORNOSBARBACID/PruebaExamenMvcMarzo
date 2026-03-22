using Microsoft.EntityFrameworkCore;
using PruebaExamenMvcMarzo.Models;

namespace PruebaExamenMvcMarzo.Data
{
    public class HospitalContext: DbContext
    {
        public HospitalContext(DbContextOptions<HospitalContext> options) : base(options) { }

        public DbSet<Cubo> Cubos{ get; set; }
        public DbSet<Compra> Compras { get; set; }
        public DbSet<Usuario_cubos> Usuarios{ get; set; }
    }
}
