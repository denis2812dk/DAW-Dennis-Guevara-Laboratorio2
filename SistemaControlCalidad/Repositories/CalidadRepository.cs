using SistemaControlCalidad.Models;

namespace SistemaControlCalidad.Repositories
{
    public class CalidadRepository
    {


        private static readonly List<InspeccionCalidad> inspecciones = new();
        private static bool datosInicializados = false;

        public CalidadRepository() {

            if (!datosInicializados) {
                InicializarDatos();
                datosInicializados=true;

            }
        
        }
        public List<InspeccionCalidad> ObtenerTodas()
        {
            return inspecciones
                .OrderByDescending(i => i.FechaInspeccion)
                .ToList();
        }
        public InspeccionCalidad? ObtenerPorId(int id)
        {
            return inspecciones.FirstOrDefault(i => i.Id == id);

        }

        public List<InspeccionCalidad> ObtenerAprobadas()
        {
            return inspecciones
                .Where(i => i.Resultado.Equals(
                    "Aprobado",
                    StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public List<InspeccionCalidad> ObtenerRechazadas()
        {
            return inspecciones
                .Where(i => i.Resultado.Equals(
                    "Rechazado",
                    StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public List<InspeccionCalidad> Buscar(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
            {
                return ObtenerTodas();
            }

            texto = texto.Trim().ToLower();

            return inspecciones
                .Where(i =>
                    i.NumeroInspeccion.ToLower().Contains(texto) ||
                    i.Lote.ToLower().Contains(texto) ||
                    i.Producto.ToLower().Contains(texto) ||
                    i.Inspector.ToLower().Contains(texto) ||
                    i.Resultado.ToLower().Contains(texto) ||
                    (i.TipoDefecto != null &&
                     i.TipoDefecto.ToLower().Contains(texto)))
                .OrderByDescending(i => i.FechaInspeccion)
                .ToList();
        }

        public List<InspeccionCalidad> Filtrar(
           string? resultado,
           string? producto,
           string? inspector)
        {
            IEnumerable<InspeccionCalidad> consulta = inspecciones;

            if (!string.IsNullOrWhiteSpace(resultado))
            {
                consulta = consulta.Where(i =>
                    i.Resultado.Equals(
                        resultado,
                        StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(producto))
            {
                consulta = consulta.Where(i =>
                    i.Producto.Equals(
                        producto,
                        StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(inspector))
            {
                consulta = consulta.Where(i =>
                    i.Inspector.Equals(
                        inspector,
                        StringComparison.OrdinalIgnoreCase));
            }

            return consulta
                .OrderByDescending(i => i.FechaInspeccion)
                .ToList();
        }

        public bool ExisteNumeroInspeccion(
            string numeroInspeccion,
            int? idExcluir = null)
        {
            return inspecciones.Any(i =>
                i.NumeroInspeccion.Equals(
                    numeroInspeccion,
                    StringComparison.OrdinalIgnoreCase)
                && (!idExcluir.HasValue || i.Id != idExcluir.Value));
        }

        public void Agregar(InspeccionCalidad inspeccion)
        {
            inspeccion.Id = inspecciones.Any()
                ? inspecciones.Max(i => i.Id) + 1
                : 1;

            inspecciones.Add(inspeccion);
        }

        public bool Actualizar(InspeccionCalidad inspeccionActualizada)
        {
            InspeccionCalidad? inspeccion =
                ObtenerPorId(inspeccionActualizada.Id);

            if (inspeccion == null)
            {
                return false;
            }

            inspeccion.NumeroInspeccion =
                inspeccionActualizada.NumeroInspeccion;

            inspeccion.Lote = inspeccionActualizada.Lote;
            inspeccion.Producto = inspeccionActualizada.Producto;
            inspeccion.Inspector = inspeccionActualizada.Inspector;

            inspeccion.CantidadInspeccionada =
                inspeccionActualizada.CantidadInspeccionada;

            inspeccion.CantidadDefectuosa =
                inspeccionActualizada.CantidadDefectuosa;

            inspeccion.Resultado = inspeccionActualizada.Resultado;
            inspeccion.TipoDefecto = inspeccionActualizada.TipoDefecto;
            inspeccion.FechaInspeccion =
                inspeccionActualizada.FechaInspeccion;

            return true;
        }

        public bool Eliminar(int id)
        {
            InspeccionCalidad? inspeccion = ObtenerPorId(id);

            if (inspeccion == null)
            {
                return false;
            }

            inspecciones.Remove(inspeccion);
            return true;
        }

        public decimal CalcularPorcentajeDefectos()
        {
            int totalInspeccionado =
                inspecciones.Sum(i => i.CantidadInspeccionada);

            int totalDefectuoso =
                inspecciones.Sum(i => i.CantidadDefectuosa);

            if (totalInspeccionado == 0)
            {
                return 0;
            }

            return Math.Round(
                (decimal)totalDefectuoso / totalInspeccionado * 100,
                2);
        }

        public List<string> ObtenerProductos()
        {
            return inspecciones
                .Select(i => i.Producto)
                .Distinct()
                .OrderBy(p => p)
                .ToList();
        }

        public List<string> ObtenerInspectores()
        {
            return inspecciones
                .Select(i => i.Inspector)
                .Distinct()
                .OrderBy(i => i)
                .ToList();
        }


        private void InicializarDatos()
        {
            string[] productos =
            {
                "Teléfono Modelo A",
                "Teléfono Modelo B",
                "Cargador USB-C",
                "Audífonos Bluetooth",
                "Batería Externa"
            };

            string[] inspectores =
            {
                "Carlos Martínez",
                "Ana López",
                "José Hernández",
                "María Rodríguez",
                "Luis García"
            };

            string[] defectos =
            {
                "Sin defecto",
                "Pantalla dañada",
                "Batería defectuosa",
                "Problema de carga",
                "Daño estético",
                "Falla de audio"
            };

            Random random = new Random(10);

            for (int numero = 1; numero <= 35; numero++)
            {
                int cantidadInspeccionada = random.Next(80, 301);
                int cantidadDefectuosa = random.Next(0, 20);

                decimal porcentaje =
                    (decimal)cantidadDefectuosa /
                    cantidadInspeccionada * 100;

                string resultado =
                    porcentaje <= 5 ? "Aprobado" : "Rechazado";

                string tipoDefecto =
                    cantidadDefectuosa == 0
                        ? "Sin defecto"
                        : defectos[random.Next(1, defectos.Length)];

                inspecciones.Add(new InspeccionCalidad
                {
                    Id = numero,
                    NumeroInspeccion = $"INS-{numero:000}",
                    Lote = $"LOTE-{1000 + numero}",
                    Producto = productos[random.Next(productos.Length)],
                    Inspector = inspectores[random.Next(inspectores.Length)],
                    CantidadInspeccionada = cantidadInspeccionada,
                    CantidadDefectuosa = cantidadDefectuosa,
                    Resultado = resultado,
                    TipoDefecto = tipoDefecto,
                    FechaInspeccion = DateTime.Today.AddDays(-numero)
                });
            }
        }



    }
}
