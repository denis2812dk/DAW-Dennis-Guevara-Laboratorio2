using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SistemaControlCalidad.Models;
using SistemaControlCalidad.Repositories;
using SistemaControlCalidad.ViewModels;
        

namespace SistemaControlCalidad.Controllers
{
    public class CalidadController : Controller
    {
        private readonly CalidadRepository _repository;

        public CalidadController(CalidadRepository repository)
        {
            _repository = repository;
        }

            public IActionResult Index()
        {
            List<InspeccionCalidad> inspecciones =
                _repository.ObtenerTodas();

            CargarListas();

            return View(inspecciones);
        }

        public IActionResult Details(int id)
        {
            InspeccionCalidad? inspeccion =
                _repository.ObtenerPorId(id);

            if (inspeccion == null)
            {
                return NotFound();
            }

            InspeccionViewModel viewModel =
                new InspeccionViewModel
                {
                    Inspeccion = inspeccion,
                    PorcentajeDefectos =
                        inspeccion.CalcularPorcentajeDefectos()
                };

            return View(viewModel);
        }
        [HttpGet]
        public IActionResult Create()
        {
            CargarListas();

            return View(new InspeccionCalidad
            {
                FechaInspeccion = DateTime.Today
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(InspeccionCalidad inspeccion)
        {
            ValidarInspeccion(inspeccion);

            if (_repository.ExisteNumeroInspeccion(
                inspeccion.NumeroInspeccion))
            {
                ModelState.AddModelError(
                    nameof(inspeccion.NumeroInspeccion),
                    "El número de inspección ya existe.");
            }

            if (!ModelState.IsValid)
            {
                CargarListas();
                return View(inspeccion);
            }

            inspeccion.Resultado = DeterminarResultado(inspeccion);

            NormalizarTipoDefecto(inspeccion);

            _repository.Agregar(inspeccion);

            TempData["MensajeExito"] =
                "La inspección fue registrada correctamente.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [HttpGet]
        public IActionResult Edit(int id)
        {
            InspeccionCalidad? inspeccion =
                _repository.ObtenerPorId(id);

            if (inspeccion == null)
            {
                return NotFound();
            }

            CargarListas(
                inspeccion.Producto,
                inspeccion.Inspector);

            return View(inspeccion);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(
        int id,
        InspeccionCalidad inspeccion)
        {
            if (id != inspeccion.Id)
            {
                return BadRequest();
            }

            ValidarInspeccion(inspeccion);

            if (_repository.ExisteNumeroInspeccion(
                inspeccion.NumeroInspeccion,
                inspeccion.Id))
            {
                ModelState.AddModelError(
                    nameof(inspeccion.NumeroInspeccion),
                    "El número de inspección ya existe.");
            }

            if (!ModelState.IsValid)
            {
                CargarListas();
                return View(inspeccion);
            }

            inspeccion.Resultado =
                DeterminarResultado(inspeccion);

            NormalizarTipoDefecto(inspeccion);

            bool actualizado =
                _repository.Actualizar(inspeccion);

            if (!actualizado)
            {
                return NotFound();
            }

            TempData["MensajeExito"] =
                "La inspección fue actualizada correctamente.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            InspeccionCalidad? inspeccion =
                _repository.ObtenerPorId(id);

            if (inspeccion == null)
            {
                return NotFound();
            }

            return View(inspeccion);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            bool eliminada = _repository.Eliminar(id);

            if (!eliminada)
            {
                return NotFound();
            }

            TempData["MensajeExito"] =
                "La inspección fue eliminada correctamente.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Buscar(string? texto)
        {
            List<InspeccionCalidad> resultados =
                _repository.Buscar(texto ?? string.Empty);

            ViewBag.TextoBusqueda = texto;

            CargarListas();

            return View("Index", resultados);
        }

        [HttpGet]
        public IActionResult Filtrar(
        string? resultado,
        string? producto,
        string? inspector)
        {
            List<InspeccionCalidad> resultados =
                _repository.Filtrar(
                    resultado,
                    producto,
                    inspector);

            ViewBag.ResultadoSeleccionado = resultado;

            ViewBag.Productos = new SelectList(
                _repository.ObtenerProductos(),
                producto);

            ViewBag.Inspectores = new SelectList(
                _repository.ObtenerInspectores(),
                inspector);

            return View("Index", resultados);
        }
        public IActionResult Dashboard()
        {
            List<InspeccionCalidad> inspecciones =
                _repository.ObtenerTodas();

            int total = inspecciones.Count;

            int aprobadas = inspecciones.Count(i =>
                i.Resultado.Equals(
                    "Aprobado",
                    StringComparison.OrdinalIgnoreCase));

            int rechazadas = inspecciones.Count(i =>
                i.Resultado.Equals(
                    "Rechazado",
                    StringComparison.OrdinalIgnoreCase));

            DashboardCalidadViewModel viewModel =
                new DashboardCalidadViewModel
                {
                    TotalInspecciones = total,

                    TotalAprobadas = aprobadas,

                    TotalRechazadas = rechazadas,

                    PorcentajeAprobacion = total == 0
                        ? 0
                        : Math.Round(
                            (decimal)aprobadas / total * 100,
                            2),

                    PromedioDefectos =
                        _repository.CalcularPorcentajeDefectos(),

                    MejorInspector =
                        ObtenerMejorInspector(inspecciones),

                    ProductoConMasDefectos =
                        ObtenerProductoConMasDefectos(inspecciones),

                    UltimasInspecciones = inspecciones
                        .OrderByDescending(i => i.FechaInspeccion)
                        .Take(5)
                        .ToList()
                };

            return View(viewModel);
        }

        private void ValidarInspeccion(
            InspeccionCalidad inspeccion)
        {
            if (inspeccion.CantidadDefectuosa >
                inspeccion.CantidadInspeccionada)
            {
                ModelState.AddModelError(
                    nameof(inspeccion.CantidadDefectuosa),
                    "La cantidad defectuosa no puede superar la cantidad inspeccionada.");
            }

            if (inspeccion.FechaInspeccion >
                DateTime.Today)
            {
                ModelState.AddModelError(
                    nameof(inspeccion.FechaInspeccion),
                    "La fecha de inspección no puede ser futura.");
            }
        }

        private static string DeterminarResultado(
            InspeccionCalidad inspeccion)
        {
            decimal porcentaje =
                inspeccion.CalcularPorcentajeDefectos();

            return porcentaje <= 5
                ? "Aprobado"
                : "Rechazado";
        }

        private static void NormalizarTipoDefecto(
            InspeccionCalidad inspeccion)
        {
            if (inspeccion.CantidadDefectuosa == 0)
            {
                inspeccion.TipoDefecto = "Sin defecto";
            }
        }

        private void CargarListas(
            string? productoSeleccionado = null,
            string? inspectorSeleccionado = null)
            {
            ViewBag.Productos = new SelectList(
                _repository.ObtenerProductos(),
                productoSeleccionado);

            ViewBag.Inspectores = new SelectList(
                _repository.ObtenerInspectores(),
                inspectorSeleccionado);

            ViewBag.Resultados = new SelectList(
                new[] { "Aprobado", "Rechazado" });
            }

        private static string ObtenerMejorInspector(
            List<InspeccionCalidad> inspecciones)
        {
            if (inspecciones.Count == 0)
            {
                return "Sin información";
            }

            return inspecciones
                .GroupBy(i => i.Inspector)
                .Select(grupo => new
                {
                    Inspector = grupo.Key,
                    PorcentajeAprobacion =
                        grupo.Count() == 0
                            ? 0
                            : (decimal)grupo.Count(i =>
                                i.Resultado == "Aprobado")
                              / grupo.Count() * 100
                })
                .OrderByDescending(i =>
                    i.PorcentajeAprobacion)
                .ThenBy(i => i.Inspector)
                .First()
                .Inspector;
        }

        private static string ObtenerProductoConMasDefectos(
            List<InspeccionCalidad> inspecciones)
        {
            if (inspecciones.Count == 0)
            {
                return "Sin información";
            }

            return inspecciones
                .GroupBy(i => i.Producto)
                .Select(grupo => new
                {
                    Producto = grupo.Key,
                    TotalInspeccionado =
                        grupo.Sum(i =>
                            i.CantidadInspeccionada),
                    TotalDefectuoso =
                        grupo.Sum(i =>
                            i.CantidadDefectuosa)
                })
                .Where(i => i.TotalInspeccionado > 0)
                .OrderByDescending(i =>
                    (decimal)i.TotalDefectuoso /
                    i.TotalInspeccionado)
                .FirstOrDefault()?.Producto
                ?? "Sin información";
        }


    }

}