using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;
using System.Threading.Tasks;
namespace GestionDePersonas.UI.Controllers
{
    public class GestionDePersonasActivasController(ServicioApi servicioApis) : Controller
    {
        private readonly ServicioApi _servicioApis = servicioApis;
        public async Task<IActionResult> Index()
        {
            List<Model.Persona> lista;
            try
            {         
                lista = await _servicioApis.ObtenerPersonasActivasAsync();
                ViewData["ProblemasAlConsultar"] = false;
                return View(lista);
            }
            catch 
            {
                lista = [];
                ViewData["ProblemasAlConsultar"] = true;
                return View(lista);
            }
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Model.Persona persona)
        {
            try
            {
                await  _servicioApis.AgregarPersonaAsync(persona);
                ViewData["ProblemasAlInsertar"] = false;
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                ViewData["ProblemasAlInsertar"] = true;
                return View();
            }
        }


        public async Task<IActionResult> Edit(int id)
        {
            Model.Persona persona;

            try
            {
                persona = await _servicioApis.ObtenerPersonaPorIdAsync(id);
                return View(persona);
            }
            catch (Exception ex)
            {

                return View(); ;
            }

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Model.Persona persona)
        {
            try
            {
                await _servicioApis.EditarPersonaAsync(persona);
                ViewData["ProblemasAlEditar"] = false;
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                ViewData["ProblemasAlEditar"] = true;
                return View();
            }
        }


       
    }


}
