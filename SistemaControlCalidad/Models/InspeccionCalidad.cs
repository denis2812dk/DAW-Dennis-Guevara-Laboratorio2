using System.ComponentModel.DataAnnotations;

namespace SistemaControlCalidad.Models
{
    public class InspeccionCalidad
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El número de inspección es obligatorio")]
        [Display(Name = "Número de inspección")]
        public string NumeroInspeccion { get; set; } = string.Empty;

        [Required(ErrorMessage = "El lote es obligatorio")]
        public string Lote { get; set; } = string.Empty;

        [Required(ErrorMessage = "El producto es obligatorio")]
        public string Producto { get; set; } = string.Empty;

        [Required(ErrorMessage = "El inspector es obligatorio")]
        public string Inspector { get; set; } = string.Empty;

        [Range(1, int.MaxValue,
            ErrorMessage = "La cantidad inspeccionada debe ser mayor que cero")]
        [Display(Name = "Cantidad inspeccionada")]
        public int CantidadInspeccionada { get; set; }

        [Range(0, int.MaxValue,
            ErrorMessage = "La cantidad defectuosa no puede ser negativa")]
        [Display(Name = "Cantidad defectuosa")]
        public int CantidadDefectuosa { get; set; }

        [Required(ErrorMessage = "El resultado es obligatorio")]
        public string Resultado { get; set; } = string.Empty;

        [Display(Name = "Tipo de defecto")]
        public string? TipoDefecto { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Fecha de inspección")]
        public DateTime FechaInspeccion { get; set; } = DateTime.Today;

        public decimal CalcularPorcentajeDefectos()
        {
            if (CantidadInspeccionada <= 0)
                return 0;

            return Math.Round(
                (decimal)CantidadDefectuosa / CantidadInspeccionada * 100,
                2
            );
        }
    }
}
