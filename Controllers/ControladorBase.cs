using System.Net;
using Microsoft.AspNetCore.Mvc;
using Turnero.Enums;
using Turnero.Utils;

namespace Turnero.Controllers
{
    /// <summary>
    /// Base de los controladores de la API: concentra la conversión de Result (servicios)
    /// a Respuesta (HTTP) para que todos los endpoints respondan con el mismo formato y criterio.
    /// </summary>
    public abstract class ControladorBase : ControllerBase
    {
        /// <summary>Código HTTP que corresponde a cada tipo de error de negocio.</summary>
        protected static HttpStatusCode CodigoHttp(TipoError? Tipo) => Tipo switch
        {
            TipoError.NoEncontrado => HttpStatusCode.NotFound,
            TipoError.Validacion => HttpStatusCode.BadRequest,
            TipoError.Conflicto => HttpStatusCode.Conflict,
            // Un Failure sin tipo sería un error de programación en el servicio
            _ => HttpStatusCode.InternalServerError
        };

        protected static Respuesta ConstruirRespuesta(Result Resultado, HttpStatusCode CodigoExito = HttpStatusCode.OK)
            => Resultado.IsSuccess
                ? Respuesta.Exito(null, CodigoExito)
                : Fallo(Resultado);

        protected static Respuesta ConstruirRespuesta<T>(Result<T> Resultado, HttpStatusCode CodigoExito = HttpStatusCode.OK)
            => Resultado.IsSuccess
                ? Respuesta.Exito(Resultado.Value, CodigoExito)
                : Fallo(Resultado);

        protected IActionResult Responder(Result Resultado, HttpStatusCode CodigoExito = HttpStatusCode.OK)
            => Enviar(ConstruirRespuesta(Resultado, CodigoExito));

        protected IActionResult Responder<T>(Result<T> Resultado, HttpStatusCode CodigoExito = HttpStatusCode.OK)
            => Enviar(ConstruirRespuesta(Resultado, CodigoExito));

        private static Respuesta Fallo(Result Resultado)
            => Respuesta.Fallo(Resultado.ErrorMessage ?? "Ocurrió un error", CodigoHttp(Resultado.TipoError));

        // El código HTTP real de la respuesta coincide siempre con el que viaja dentro de Respuesta
        private ObjectResult Enviar(Respuesta RespuestaApi)
            => StatusCode((int)RespuestaApi.HttpStatusCode, RespuestaApi);
    }
}
