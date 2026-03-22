using Microsoft.EntityFrameworkCore;
using PruebaExamenMvcMarzo.Data;
using PruebaExamenMvcMarzo.Models;

namespace PruebaExamenMvcMarzo.Repositories
{
    public class RepositoryUsuarios
    {
        HospitalContext context;
        public RepositoryUsuarios(HospitalContext context)
        {
            this.context = context;
        }
        public async Task<Usuario_cubos> LogIn(string nombre, string contrasena)
        {
            var consulta = from datos in this.context.Usuarios
                           where datos.Nombre == nombre && datos.Contraseña == contrasena
                           select datos;
            return await consulta.FirstOrDefaultAsync();
        }
    }
}
