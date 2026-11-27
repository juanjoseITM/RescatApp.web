using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace RescatApp.Web.Models
{
    // La API usa nombres con guion bajo (id_refugio); aquí se mapean a PascalCase
    public class Refugio
    {
        [JsonPropertyName("id_refugio")]
        public int IdRefugio { get; set; }

        [JsonPropertyName("nombre_refugio")]
        [Display(Name = "Nombre")]
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        public string? NombreRefugio { get; set; }

        [JsonPropertyName("direccion")]
        [Display(Name = "Dirección")]
        public string? Direccion { get; set; }

        [JsonPropertyName("telefono")]
        [Display(Name = "Teléfono")]
        public string? Telefono { get; set; }

        [JsonPropertyName("descripcion")]
        [Display(Name = "Descripción")]
        public string? Descripcion { get; set; }
    }
}
