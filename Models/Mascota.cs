using System.ComponentModel.DataAnnotations;

namespace RescatApp.Web.Models
{
    public class Mascota
    {
        public int IdMascota { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "La especie es obligatoria.")]
        public string Especie { get; set; } = string.Empty;

        public string? Raza { get; set; }

        [Display(Name = "Edad aproximada")]
        [Range(0, 40, ErrorMessage = "La edad debe estar entre 0 y 40.")]
        public int? EdadAprox { get; set; }

        public string? Sexo { get; set; }

        [Display(Name = "Tamaño")]
        public string? Tamano { get; set; }

        [Display(Name = "Estado de salud")]
        public string? EstadoSalud { get; set; }

        [Display(Name = "Descripción")]
        public string? Descripcion { get; set; }

        public DateTime FechaIngreso { get; set; } = DateTime.Now;

        [Display(Name = "Estado de adopción")]
        public string EstadoAdopcion { get; set; } = "Disponible";

        [Display(Name = "Rescatista")]
        [Range(1, int.MaxValue, ErrorMessage = "Seleccione el rescatista.")]
        public int IdRescatista { get; set; }
    }
}
