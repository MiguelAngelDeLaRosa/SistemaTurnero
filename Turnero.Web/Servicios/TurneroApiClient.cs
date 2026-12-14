using System.Net.Http.Json;
using System.Text.Json;
using Turnero.Web.Modelos;

namespace Turnero.Web.Servicios
{
    /// <summary>
    /// Acceso a la API del Turnero. Todas las llamadas devuelven RespuestaApi, también cuando
    /// la API responde un error o no está disponible, para que las pantallas solo muestren Mensaje.
    /// </summary>
    public class TurneroApiClient
    {
        private readonly HttpClient Http;
        private readonly ILogger<TurneroApiClient> Logger;

        public TurneroApiClient(HttpClient Http, ILogger<TurneroApiClient> Logger)
        {
            this.Http = Http;
            this.Logger = Logger;
        }

        // ---------- Consultas ----------

        public Task<RespuestaApi<List<TipoServicioModelo>>> ObtenerTiposServicio()
            => EnviarAsync<List<TipoServicioModelo>>(() => Http.GetAsync("api/TiposServicio"));

        public Task<RespuestaApi<List<EstacionModelo>>> ObtenerEstaciones()
            => EnviarAsync<List<EstacionModelo>>(() => Http.GetAsync("api/Estaciones"));

        public Task<RespuestaApi<EstacionModelo>> ObtenerEstacion(int IdEstacion)
            => EnviarAsync<EstacionModelo>(() => Http.GetAsync($"api/Estaciones/{IdEstacion}"));

        // La API los devuelve ordenados por hora de emisión: el primero es el siguiente a llamar
        public Task<RespuestaApi<List<TurnoModelo>>> ObtenerTurnosEnEspera()
            => EnviarAsync<List<TurnoModelo>>(() => Http.GetAsync($"api/Turnos/estado/{(int)EstadoTurno.Esperando}"));

        // ---------- Operaciones ----------

        public Task<RespuestaApi<TurnoModelo>> TomarTurno(int IdTipoServicio)
            => EnviarAsync<TurnoModelo>(() => Http.PostAsJsonAsync("api/Turnos", new { IdTipoServicio }));

        public Task<RespuestaApi<object>> Llamar(int IdTurno, int IdEstacion)
            => EnviarAsync<object>(() => Http.PostAsync($"api/Turnos/{IdTurno}/llamar/{IdEstacion}", null));

        public Task<RespuestaApi<object>> Atender(int IdTurno, int IdEstacion)
            => EnviarAsync<object>(() => Http.PostAsync($"api/Turnos/{IdTurno}/atender/{IdEstacion}", null));

        public Task<RespuestaApi<object>> Completar(int IdTurno)
            => EnviarAsync<object>(() => Http.PostAsync($"api/Turnos/{IdTurno}/completar", null));

        public Task<RespuestaApi<object>> Cancelar(int IdTurno)
            => EnviarAsync<object>(() => Http.PostAsync($"api/Turnos/{IdTurno}/cancelar", null));

        /// <summary>
        /// Ejecuta la petición y lee la Respuesta sin importar el código HTTP: en los 4xx la API
        /// también manda el formato Respuesta con el mensaje que se le muestra al usuario.
        /// </summary>
        private async Task<RespuestaApi<T>> EnviarAsync<T>(Func<Task<HttpResponseMessage>> Peticion)
        {
            try
            {
                using var Respuesta = await Peticion();
                var Contenido = await Respuesta.Content.ReadFromJsonAsync<RespuestaApi<T>>();
                return Contenido ?? RespuestaApi<T>.Error("La API devolvió una respuesta vacía", Respuesta.StatusCode);
            }
            catch (Exception Ex) when (Ex is HttpRequestException or TaskCanceledException)
            {
                Logger.LogWarning(Ex, "No se pudo conectar con la API");
                return RespuestaApi<T>.Error("No se pudo conectar con la API");
            }
            catch (JsonException Ex)
            {
                // Ej. un 500 sin el formato Respuesta
                Logger.LogError(Ex, "La API devolvió una respuesta con formato inesperado");
                return RespuestaApi<T>.Error("La API devolvió una respuesta inesperada");
            }
        }
    }
}
