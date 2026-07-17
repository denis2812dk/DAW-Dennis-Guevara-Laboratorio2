using SistemaControlCalidad.Models;

namespace SistemaControlCalidad.ViewModels
{
    public class InspeccionViewModel    
    {

        public InspeccionCalidad Inspeccion { get; set; }
           = new InspeccionCalidad();

        public decimal PorcentajeDefectos { get; set; }

        public string NivelCalidad
        {
            get
            {
                if (PorcentajeDefectos == 0)
                {
                    return "Excelente";
                }

                if (PorcentajeDefectos <= 2)
                {
                    return "Bueno";
                }

                if (PorcentajeDefectos <= 5)
                {
                    return "Regular";
                }

                return "Crítico";
            }
        }

        public string ClaseCss
        {
            get
            {
                return NivelCalidad switch
                {
                    "Excelente" => "text-success",
                    "Bueno" => "text-primary",
                    "Regular" => "text-warning",
                    "Crítico" => "text-danger",
                    _ => "text-secondary"
                };
            }
        }

    }
}
