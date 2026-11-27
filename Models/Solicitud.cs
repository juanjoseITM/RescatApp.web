using System.ComponentModel.DataAnnotations;

namespace RescatApp.Web.Models
{
    public class Solicitud
    {
        public int IdSolicitud { get; set; }

        [Display(Name = "Mascota")]
        [Range(1, int.MaxValue, ErrorMessage = "Seleccione la mascota.")]
        public int IdMascota { get; set; }

        [Display(Name = "Adoptante")]
        [Range(1, int.MaxValue, ErrorMessage = "Seleccione el adoptante.")]
        public int IdAdoptante { get; set; }

        public DateTime FechaSolicitud { get; set; } = DateTime.Now;

        public string EstadoSolicitud { get; set; } = "Pendiente";
    }
}
