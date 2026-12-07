using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using T2_DSW.Data;
using T2_DSW.Models;

namespace T2_DSW.Controllers
{
    public class OperacionesController : Controller
    {
        private readonly OperacionRepository _opRepo;
        private readonly ClienteRepository _cliRepo;

        public OperacionesController(OperacionRepository opRepo, ClienteRepository cliRepo)
        {
            _opRepo = opRepo;
            _cliRepo = cliRepo;
        }

        private void CargarClientes(int? seleccionado = null)
        {
            var clientes = _cliRepo.Listar();
            ViewBag.Clientes = new SelectList(clientes, "IdCliente", "RazonSocial", seleccionado);
        }

        public IActionResult Index()
        {
            return View(_opRepo.Listar());
        }

        public IActionResult Create()
        {
            CargarClientes();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Operacion operacion)
        {
            if (!ModelState.IsValid)
            {
                CargarClientes(operacion.IdCliente);
                return View(operacion);
            }

            try
            {
                _opRepo.Registrar(operacion);
                TempData["Mensaje"] = "Operación aduanera registrada correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error al registrar (verifique que el código OP no esté duplicado): " + ex.Message;
                CargarClientes(operacion.IdCliente);
                return View(operacion);
            }
        }

        public IActionResult Edit(int id)
        {
            var op = _opRepo.ObtenerPorId(id);
            if (op == null) return NotFound();

            CargarClientes(op.IdCliente);
            return View(op);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Operacion operacion)
        {
            if (!ModelState.IsValid)
            {
                CargarClientes(operacion.IdCliente);
                return View(operacion);
            }

            try
            {
                _opRepo.Actualizar(operacion);
                TempData["Mensaje"] = "Operación actualizada correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error al actualizar: " + ex.Message;
                CargarClientes(operacion.IdCliente);
                return View(operacion);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Cerrar(int id)
        {
            _opRepo.Cerrar(id);
            TempData["Mensaje"] = "Operación marcada como Cerrada.";
            return RedirectToAction(nameof(Index));
        }
    }
}
