using Microsoft.AspNetCore.Mvc;
using PracticaPruebaMarta.Models;
using PracticaPruebaMarta.Repositories;

namespace PracticaPruebaMarta.Controllers
{
    public class UsuariosController : Controller
    {
        RepositoryUsuarios repo;
        public UsuariosController()
        {
            this.repo = new RepositoryUsuarios();
        }
        public IActionResult Index()
        {
            List<Usuario> usuario = this.repo.GetUsuarios();
            return View(usuario);
        }
        public IActionResult Details(int idUsuario)
        {
            List<InscripcionCompleta> inscripciones = this.repo.GetInscripcionesCompletas(idUsuario);
            return View(inscripciones);
        }
    }
}
