using Microsoft.AspNetCore.Mvc;
using T2_DSW.Data;
using T2_DSW.Models;

namespace T2_DSW.Controllers
{
    public class ClientesController : Controller
    {
        private readonly ClienteRepository _repo;

        public ClientesController(ClienteRepository repo)
        {
            _repo = repo;
        }

        public IActionResult Index()
        {
            var clientes = _repo.Listar();
            return View(clientes);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Cliente cliente)
        {
            if (!ModelState.IsValid)
                return View(cliente);

            try
            {
                _repo.Registrar(cliente);
                TempData["Mensaje"] = "Cliente corporativo registrado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error al registrar (verifique que el RUC no esté duplicado): " + ex.Message;
                return View(cliente);
            }
        }

        public IActionResult Edit(int id)
        {
            var cliente = _repo.ObtenerPorId(id);
            if (cliente == null)
                return NotFound();

            return View(cliente);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Cliente cliente)
        {
            if (!ModelState.IsValid)
                return View(cliente);

            try
            {
                _repo.Actualizar(cliente);
                TempData["Mensaje"] = "Cliente actualizado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error al actualizar: " + ex.Message;
                return View(cliente);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            _repo.Eliminar(id);
            TempData["Mensaje"] = "Cliente desactivado correctamente.";
            return RedirectToAction(nameof(Index));
        }
    }
}
