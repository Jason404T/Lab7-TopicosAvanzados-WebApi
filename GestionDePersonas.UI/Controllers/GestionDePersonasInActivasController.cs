using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace GestionDePersonas.UI.Controllers
{
    public class GestionDePersonasInActivasController(ServicioApi servicioApi) : Controller
    {
        
        readonly ServicioApi _servicioApi = servicioApi;
        // GET: GestionDePersonasInActivasController
        public async Task<ActionResult> Index()
        { 
          var listaDeInactivos = await  _servicioApi.ObtenerPersonasInActivasAsync();
            return View(listaDeInactivos);
        }

        //// GET: GestionDePersonasInActivasController/Details/5
        //public ActionResult Details(int id)
        //{
        //    return View();
        //}

        //// GET: GestionDePersonasInActivasController/Create
        //public ActionResult Create()
        //{
        //    return View();
        //}

        //// POST: GestionDePersonasInActivasController/Create
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public ActionResult Create(IFormCollection collection)
        //{
        //    try
        //    {
        //        return RedirectToAction(nameof(Index));
        //    }
        //    catch
        //    {
        //        return View();
        //    }
        //}

        //// GET: GestionDePersonasInActivasController/Edit/5
        //public ActionResult Edit(int id)
        //{
        //    return View();
        //}

        //// POST: GestionDePersonasInActivasController/Edit/5
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public ActionResult Edit(int id, IFormCollection collection)
        //{
        //    try
        //    {
        //        return RedirectToAction(nameof(Index));
        //    }
        //    catch
        //    {
        //        return View();
        //    }
        //}

        //// GET: GestionDePersonasInActivasController/Delete/5
        //public ActionResult Delete(int id)
        //{
        //    return View();
        //}

        //// POST: GestionDePersonasInActivasController/Delete/5
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public ActionResult Delete(int id, IFormCollection collection)
        //{
        //    try
        //    {
        //        return RedirectToAction(nameof(Index));
        //    }
        //    catch
        //    {
        //        return View();
        //    }
        //}
    }
}
