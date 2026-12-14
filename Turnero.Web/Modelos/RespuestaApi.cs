using System.Net;

namespace Turnero.Web.Modelos
{
    /// <summary>
    /// Formato con el que responde la API (Respuesta). Value se tipa según el endpoint;
    /// en las operaciones que no devuelven datos se usa object.
    /// </summary>
    public class RespuestaApi<T>
    {
        public HttpStatusCode HttpStatusCode { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? Mensaje { get; set; }
        public T? Value { get; set; }

        public bool Exito => Status == "TodoBien";

        public static RespuestaApi<T> Error(string Mensaje, HttpStatusCode Codigo = HttpStatusCode.ServiceUnavailable)
            => new() { Status = "Error", Mensaje = Mensaje, HttpStatusCode = Codigo };
    }
}
