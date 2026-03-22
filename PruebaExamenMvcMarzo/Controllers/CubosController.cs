using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using PruebaExamenMvcMarzo.Extensions;
using PruebaExamenMvcMarzo.Models;
using PruebaExamenMvcMarzo.Repositories;

namespace PruebaExamenMvcMarzo.Controllers
{
    public class CubosController : Controller
    {
        private IMemoryCache memoryCache;
        RepositoryCubos repo;
        public CubosController(RepositoryCubos repo, IMemoryCache memoryCache)
        {
            this.repo = repo;
            this.memoryCache = memoryCache;
        }
        public async Task<IActionResult> Index()
        {
            List<Cubo> cubos = await this.repo.LoadCubosAsync();
            return View(cubos);
        }
        public async Task<IActionResult> Details(int id)
        {
            Cubo cubo = await this.repo.FindCuboAsync(id);
            return View(cubo);
        }
        public async Task<IActionResult> Update(int id)
        {
            Cubo cubo = await this.repo.FindCuboAsync(id);
            return View(cubo);
        }
        [HttpPost]
        public async Task<IActionResult> Update(Cubo cubo)
        {
            await this.repo.UpdateCuboAsync(cubo.IdCubo, cubo.Nombre, cubo.Modelo, cubo.Marca, cubo.Imagen, cubo.Precio);
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Cubo cubo)
        {
            await this.repo.InsertCuboAsync(cubo);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> AddCarrito(int id)
        {
            if (HttpContext.Session.Get<List<CuboCarrito>>("CUBOS") != null)
            {
                List<CuboCarrito> cubos = HttpContext.Session.Get<List<CuboCarrito>>("CUBOS");
                CuboCarrito cubo = await this.repo.FindCuboCarritoAsync(id);
                if (cubos.FirstOrDefault(c => c.IdCubo == id) != null)
                    cubos.Find(c => c.IdCubo == id).Cantidad++;
                else
                {
                    cubos.Add(cubo);
                }
                HttpContext.Session.Set("CUBOS", cubos);
            }
            else
            {
                List<CuboCarrito> cubos = new List<CuboCarrito>();
                CuboCarrito cubo = await this.repo.FindCuboCarritoAsync(id);
                cubos.Add(cubo);
                HttpContext.Session.Set("CUBOS", cubos);
            }
            return RedirectToAction("Index");
        }
        public IActionResult VerCarrito()
        {
            List<CuboCarrito> cubos = HttpContext.Session.Get<List<CuboCarrito>>("CUBOS");
            if (cubos == null)
            {
                return View();
            }
            return View(cubos);
        }
        public IActionResult CubosFavoritos()
        {
            if (this.memoryCache.Get("FAVORITOS") == null)
            {
                ViewData["MENSAJE"] = "No tenemos favoritos";
                return View();
            }
            else
            {
                List<Cubo> favoritos = this.memoryCache.Get<List<Cubo>>("FAVORITOS");
                return View(favoritos);
            }
        }
        public async Task<IActionResult> AddFavoritos(int id)
        {
            Cubo cubo = await this.repo.FindCuboAsync(id);
            List<Cubo> favoritos;
            if (this.memoryCache.Get("FAVORITOS") == null)
            {
                favoritos = new List<Cubo>();
                favoritos.Add(cubo);
                this.memoryCache.Set("FAVORITOS", favoritos);
            }
            else
            {
                favoritos = this.memoryCache.Get<List<Cubo>>("FAVORITOS");
                if (!favoritos.Any(c => c.IdCubo == id))
                {
                    favoritos.Add(cubo);
                    this.memoryCache.Set("FAVORITOS", favoritos);
                }
            }
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> DeleteFavorito(int id)
        {
            List<Cubo> favoritos = this.memoryCache.Get<List<Cubo>>("FAVORITOS");
            if (favoritos != null)
            {
                Cubo cubo = favoritos.FirstOrDefault(c => c.IdCubo == id);
                if (cubo != null)
                {
                    favoritos.Remove(cubo);
                    this.memoryCache.Set("FAVORITOS", favoritos);
                }
            }
            return RedirectToAction("CubosFavoritos");
        }
        public async Task<IActionResult> DeleteCarrito(int id)
        {
            List<CuboCarrito> cubos = HttpContext.Session.Get<List<CuboCarrito>>("CUBOS");
            if (cubos != null)
            {
                CuboCarrito cubo = cubos.FirstOrDefault(c => c.IdCubo == id);
                if (cubo != null)
                {
                    cubos.Remove(cubo);
                    HttpContext.Session.Set("CUBOS", cubos);
                }
            }
            return RedirectToAction("VerCarrito");
        }

        public async Task<IActionResult> Comprar()
        {
            List<CuboCarrito> cubos = HttpContext.Session.Get<List<CuboCarrito>>("CUBOS");
            if (cubos != null)
            {
                
                await this.repo.CompraCuboAsync(cubos);
                HttpContext.Session.Remove("CUBOS");
            }
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> VerCompras()
        {
            List<Compra> compras = await this.repo.GetComprasAsync();
            return View(compras);
        }
    }
}
