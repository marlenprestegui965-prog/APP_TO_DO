using Microsoft.AspNetCore.Mvc;
using APP_TO_DO.Models;
using APP_TO_DO.Services;

namespace APP_TO_DO.Controllers
{
    public class RecordatorioController : Controller
    {
        private readonly RecordatorioService _recordatorioService;

        public RecordatorioController(RecordatorioService recordatorioService)
        {
            _recordatorioService = recordatorioService;
        }

        // Mostrar todos los recordatorios
        public IActionResult Index()
        {
            var lista = _recordatorioService.ObtenerRecordatorios();
            return View(lista);
        }

        // Mostrar formulario
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // Guardar recordatorio
        [HttpPost]
        public IActionResult Create(Recordatorio recordatorio)
        {
            recordatorio.Completado = false;
            recordatorio.UsuarioId = 1;

            _recordatorioService.AgregarRecordatorio(recordatorio);

            return RedirectToAction("Index");
        }

        public IActionResult Edit()
        {
            return View();
        }

        public IActionResult Delete()
        {
            return View();
        }
    }
}