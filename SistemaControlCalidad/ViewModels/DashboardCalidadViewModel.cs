using SistemaControlCalidad.Models;

namespace SistemaControlCalidad.ViewModels
{
    public class DashboardCalidadViewModel
    {

        public int TotalInspecciones { get; set; }

        public int TotalAprobadas { get; set; }

        public int TotalRechazadas { get; set; }

        public decimal PorcentajeAprobacion { get; set; }

        public decimal PromedioDefectos { get; set; }

        public string MejorInspector { get; set; }
            = "Sin información";

        public string ProductoConMasDefectos { get; set; }
            = "Sin información";

        public List<InspeccionCalidad> UltimasInspecciones { get; set; }
            = new List<InspeccionCalidad>();

        public bool ExisteAlertaCritica
        {
            get
            {
                return PromedioDefectos > 5;
            }
        }

        public string EstadoGeneral
        {
            get
            {
                return ExisteAlertaCritica
                    ? "Nivel crítico"
                    : "Dentro del límite permitido";
            }
        }

    }
}
