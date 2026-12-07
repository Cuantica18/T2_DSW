using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using T2_DSW.Data;
using T2_DSW.Models;

namespace T2_DSW.Controllers
{
    public class DeudasController : Controller
    {
        private readonly DeudaRepository _deudaRepo;
        private readonly OperacionRepository _opRepo;

        public DeudasController(DeudaRepository deudaRepo, OperacionRepository opRepo)
        {
            _deudaRepo = deudaRepo;
            _opRepo = opRepo;
        }

        private void CargarCombos(int? idOp = null, int? idCon = null)
        {
            var operaciones = _opRepo.Listar().Where(o => o.Estado == "Activa").ToList();
            var conceptos = _deudaRepo.ListarConceptos()
                .Select(c => new { IdConcepto = c.IdConcepto, Descripcion = c.Descripcion }).ToList();

            ViewBag.Operaciones = new SelectList(operaciones, "IdOperacion", "CodigoOperacion", idOp);
            ViewBag.Conceptos = new SelectList(conceptos, "IdConcepto", "Descripcion", idCon);
        }

        public IActionResult Index()
        {
            return View(_deudaRepo.Listar());
        }

        public IActionResult Create()
        {
            CargarCombos();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Deuda deuda)
        {
            if (!ModelState.IsValid)
            {
                CargarCombos(deuda.IdOperacion, deuda.IdConcepto);
                return View(deuda);
            }

            try
            {
                _deudaRepo.Registrar(deuda);
                TempData["Mensaje"] = "Deuda emitida correctamente a la operación.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error al registrar deuda: " + ex.Message;
                CargarCombos(deuda.IdOperacion, deuda.IdConcepto);
                return View(deuda);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Pagar(int id, string metodoPago = "Transferencia Bancaria")
        {
            try
            {
                if (_deudaRepo.LiquidarDeuda(id, metodoPago))
                    TempData["Mensaje"] = $"Deuda #{id} liquidada y pagada correctamente ({metodoPago}).";
                else
                    TempData["Error"] = "La deuda ya fue pagada o no existe.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al procesar el pago: " + ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}