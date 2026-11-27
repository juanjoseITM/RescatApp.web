using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;

namespace RescatApp.Web.Services
{
    // Único punto de contacto con el backend: todos los controladores llaman la API por aquí
    public class ApiService
    {
        private readonly HttpClient _http;
        private readonly IHttpContextAccessor _contexto;

        public ApiService(HttpClient http, IHttpContextAccessor contexto)
        {
            _http = http;
            _contexto = contexto;
        }

        // GET: devuelve null si la API responde 404
        public async Task<T?> ObtenerAsync<T>(string ruta)
        {
            var respuesta = await _http.SendAsync(CrearPeticion(HttpMethod.Get, ruta, null));
            if (respuesta.StatusCode == HttpStatusCode.NotFound)
            {
                return default;
            }

            respuesta.EnsureSuccessStatusCode();
            return await respuesta.Content.ReadFromJsonAsync<T>();
        }

        public Task<ApiResultado> PostAsync(string ruta, object cuerpo) => EnviarAsync(HttpMethod.Post, ruta, cuerpo);

        public Task<ApiResultado> PutAsync(string ruta, object cuerpo) => EnviarAsync(HttpMethod.Put, ruta, cuerpo);

        public Task<ApiResultado> PatchAsync(string ruta, object cuerpo) => EnviarAsync(HttpMethod.Patch, ruta, cuerpo);

        public Task<ApiResultado> DeleteAsync(string ruta) => EnviarAsync(HttpMethod.Delete, ruta, null);

        private async Task<ApiResultado> EnviarAsync(HttpMethod metodo, string ruta, object? cuerpo)
        {
            var respuesta = await _http.SendAsync(CrearPeticion(metodo, ruta, cuerpo));
            var contenido = await respuesta.Content.ReadAsStringAsync();

            return respuesta.IsSuccessStatusCode
                ? new ApiResultado(true, string.Empty, contenido)
                : new ApiResultado(false, LeerMensajeDeError(contenido, respuesta.StatusCode), contenido);
        }

        private HttpRequestMessage CrearPeticion(HttpMethod metodo, string ruta, object? cuerpo)
        {
            var peticion = new HttpRequestMessage(metodo, ruta);
            if (cuerpo != null)
            {
                peticion.Content = JsonContent.Create(cuerpo);
            }

            // Si hay sesión, cada petición viaja con el token JWT que entregó el login
            var token = _contexto.HttpContext?.Session.GetString(Sesion.Token);
            if (!string.IsNullOrEmpty(token))
            {
                peticion.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            return peticion;
        }

        // La API responde { "mensaje": "..." } o, en validaciones, { "errors": { "campo": ["..."] } }
        private static string LeerMensajeDeError(string contenido, HttpStatusCode codigo)
        {
            try
            {
                using var json = JsonDocument.Parse(contenido);
                var raiz = json.RootElement;

                if (raiz.TryGetProperty("mensaje", out var mensaje))
                {
                    return mensaje.GetString() ?? codigo.ToString();
                }

                if (raiz.TryGetProperty("errors", out var errores))
                {
                    return string.Join(" ", errores.EnumerateObject()
                        .SelectMany(campo => campo.Value.EnumerateArray())
                        .Select(error => error.GetString()));
                }
            }
            catch (JsonException)
            {
                // La respuesta no era JSON: se usa el código HTTP
            }

            return $"La API respondió {(int)codigo} ({codigo}).";
        }
    }

    public record ApiResultado(bool Exito, string Mensaje, string Contenido)
    {
        public T? Leer<T>() => JsonSerializer.Deserialize<T>(Contenido, JsonSerializerOptions.Web);
    }
}
