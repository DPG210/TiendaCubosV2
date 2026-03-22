using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using TiendaCubosV2.Extensions;
using TiendaCubosV2.Helper;
using TiendaCubosV2.Models;
using TiendaCubosV2.Repositories;

namespace TiendaCubosV2.Controllers
{
    public class CubosController : Controller
    {
        private RepositoryCubos repo;
        private IMemoryCache memoryCache;
        private HelperPathProvider helper;
        public CubosController(RepositoryCubos repo, IMemoryCache memoryCache, HelperPathProvider helper) 
        { 
            this.repo = repo; 
            this.memoryCache = memoryCache;
            this.helper = helper;
        }
        public IActionResult Index()
        {
            return View();
        }
        public async Task<IActionResult> Cubos(int? idfavorito, int? idcubo)
        {
            if(idfavorito != null)
            {
                List<Cubo> cubosFavoritos;
                if(this.memoryCache.Get("FAVORITOS")== null)
                {
                    cubosFavoritos = new List<Cubo>();
                }
                else
                {
                    cubosFavoritos = this.memoryCache.Get<List<Cubo>>("FAVORITOS");
                }
                Cubo favorito = await this.repo.FindCubo(idfavorito.Value);
                cubosFavoritos.Add(favorito);
                this.memoryCache.Set("FAVORITOS", cubosFavoritos);
            }
            if(idcubo != null)
            {
                List<int> idsCubos;
                if(HttpContext.Session.GetObject<List<int>> ("IDSCUBOS") != null)
                {
                    idsCubos = HttpContext.Session.GetObject<List<int>>("IDSCUBOS");
                }
                else
                {
                    idsCubos= new List<int>();
                }
                idsCubos.Add(idcubo.Value);
                HttpContext.Session.SetObject("IDSCUBOS", idsCubos);
            }
            List<Cubo> cubos = await this.repo.GetCubosAsync();
            return View(cubos);
        }
        public async Task<IActionResult> Detalles( int idCubo)
        {
            Cubo cubo = await this.repo.FindCubo(idCubo);
            return View(cubo);
        }
        public async Task <IActionResult> Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Cubo cubo, IFormFile imagen)
        {
            if(imagen != null)
            {
                string fileName = imagen.FileName;
                string path = this.helper.MapPath(fileName);
                using (Stream stream = new FileStream(path, FileMode.Create))
                {
                    await imagen.CopyToAsync(stream);
                }
                cubo.Imagen = fileName;
            }
            await this.repo.CreateCuboAsync(cubo.IdCubo, cubo.Nombre, cubo.Modelo, cubo.Marca, cubo.Imagen, cubo.Precio);

            return RedirectToAction("Cubos");
        }
        public async Task<IActionResult> Update(int idcubo)
        {
            Cubo cubo = await this.repo.FindCubo(idcubo);
            return View(cubo);
        }
        [HttpPost]
        public async Task<IActionResult> Update(Cubo cubo)
        {
            await this.repo.UpdateCuboAsync(cubo.IdCubo, cubo.Nombre, cubo.Modelo, cubo.Marca, cubo.Precio);
            return RedirectToAction("Cubos");
        }
        public async Task <IActionResult> Carrito (int? ideliminar)
        {
            List<int> idsCubos =
                HttpContext.Session.GetObject<List<int>>("IDSCUBOS");
            if(idsCubos == null)
            {
                ViewData["Mensaje"] = "Sin compra aun";
            }
            else
            {
                if(ideliminar != null)
                {
                    idsCubos.Remove(ideliminar.Value);
                    if(idsCubos.Count == 0)
                    {
                        HttpContext.Session.Remove("IDSCUBOS");
                    }
                    else
                    {
                        HttpContext.Session.SetObject("IDSCUBOS", idsCubos);
                    }
                }
            }
            List<Cubo> cubos =
                await this.repo.GetCubosSessionAsync(idsCubos);
            return View(cubos);
        }
        public async Task<IActionResult> CubosFavoritos(int? ideliminar)
        {
            if (ideliminar != null)
            {
                List<Cubo> cubosFavoritos =
                    this.memoryCache.Get<List<Cubo>>("FAVORITOS");
                Cubo delete =
                    cubosFavoritos.Find(z => z.IdCubo == ideliminar.Value);
                cubosFavoritos.Remove(delete);
                if (cubosFavoritos.Count == 0)
                {
                    this.memoryCache.Remove("FAVORITOS");
                }
                else
                {
                    this.memoryCache.Set("FAVORITOS", cubosFavoritos);
                }
            }
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Carrito(string accion)
        {
            List<int> idsCubos =
                HttpContext.Session.GetObject<List<int>>("IDSCUBOS");
            if (idsCubos == null)
            {
                ViewData["Mensaje"] = "Sin compra aun";
            }
            else
            {
                List<Cubo> cubos = await this.repo.GetCubosSessionAsync(idsCubos);

                await this.repo.InsertCompra(cubos);

                HttpContext.Session.Remove("IDSCUBOS");
            }

            return RedirectToAction("Cubos");

        }
        public async Task <IActionResult> MisPedidos()
        {
            List<Compra> pedidos = await this.repo.GetPedidosAsync();
            return View(pedidos);
        }
    }
}
