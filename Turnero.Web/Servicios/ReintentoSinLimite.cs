using Microsoft.AspNetCore.SignalR.Client;

namespace Turnero.Web.Servicios
{
    /// <summary>
    /// Reintenta la reconexión al Hub indefinidamente. La política por defecto de SignalR se rinde
    /// tras 4 intentos (unos 40 segundos) y la TV, que nadie recarga, quedaría sin actualizarse.
    /// </summary>
    public sealed class ReintentoSinLimite : IRetryPolicy
    {
        private readonly TimeSpan Espera;

        public ReintentoSinLimite(TimeSpan Espera)
        {
            this.Espera = Espera;
        }

        // El primer intento es inmediato porque la mayoría de los cortes son momentáneos.
        // Devolver null haría que SignalR dejara de reintentar
        public TimeSpan? NextRetryDelay(RetryContext Contexto)
            => Contexto.PreviousRetryCount == 0 ? TimeSpan.Zero : Espera;
    }
}
