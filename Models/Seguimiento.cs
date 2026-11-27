using System.ComponentModel.DataAnnotations;

namespace RescatApp.Web.Models
{
    public class Seguimiento
    {
        public int IdSeguimiento { get; set; }

        public DateTime FechaSeguimiento { get; set; } = DateTime.Now;

        [Display(Name = "Peso actual (kg)")]
        [Range(0, 200, ErrorMessage = "El peso debe estar entre 0 y 200.")]
        public decimal? PesoActual { get; set; }

        [Display(Name = "Estado de salud")]
        public string? EstadoSalud { get; set; }

        public string? Observaciones { get; set; }

        [Display(Name = "Foto (URL)")]
        public string? FotoEvidencia { get; set; }

        public int IdMascota { get; set; }

        [Display(Name = "Adoptante")]
        [Range(1, int.MaxValue, ErrorMessage = "Seleccione el adoptante.")]
        public int IdAdoptante { get; set; }
    }
}
