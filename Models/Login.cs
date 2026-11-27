using System.ComponentModel.DataAnnotations;

namespace RescatApp.Web.Models
{
    // Lo que se escribe en el formulario de login
    public class LoginViewModel
    {
        [Required(ErrorMessage = "El correo es obligatorio.")]
        [EmailAddress(ErrorMessage = "El correo no es válido.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "La clave es obligatoria.")]
        [DataType(DataType.Password)]
        public string Clave { get; set; } = string.Empty;
    }

    // Lo que responde POST api/Usuarios/login
    public class LoginRespuesta
    {
        public string Token { get; set; } = string.Empty;
        public Usuario Usuario { get; set; } = new();
    }
}
