using System.ComponentModel.DataAnnotations;

namespace RescatApp.Web.Models
{
    public class Usuario
    {
        public int IdUsuario { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo es obligatorio.")]
        [EmailAddress(ErrorMessage = "El correo no es válido.")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Teléfono")]
        public string? Telefono { get; set; }

        [DataType(DataType.Password)]
        public string? Clave { get; set; }

        public string Rol { get; set; } = "Adoptante";

        public DateTime FechaRegistro { get; set; }
    }
}
