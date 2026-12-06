using System.Net;
using System.Text.Json.Serialization;
using Turnero.Enums;

namespace Turnero.Utils
{
    /// <summary>
    /// Envoltura común de todas las respuestas de la API. La arman los controladores
    /// a partir del Result de los servicios.
    /// </summary>
    public class Respuesta
    {
        public HttpStatusCode HttpStatusCode { get; init; }

        // Como texto ("TodoBien"/"Error") para que sea legible; el convertidor se aplica solo aquí
        // para no cambiar cómo se serializan los demás enums de la API
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public EstatusRespuesta Status { get; init; }

        public string? Mensaje { get; init; }
        public object? Value { get; init; }

        public static Respuesta Exito(object? Value, HttpStatusCode Codigo = HttpStatusCode.OK, string? Mensaje = null)
            => new Respuesta { HttpStatusCode = Codigo, Status = EstatusRespuesta.TodoBien, Mensaje = Mensaje, Value = Value };

        public static Respuesta Fallo(string Mensaje, HttpStatusCode Codigo, object? Value = null)
            => new Respuesta { HttpStatusCode = Codigo, Status = EstatusRespuesta.Error, Mensaje = Mensaje, Value = Value };
    }
}
