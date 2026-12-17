using Microsoft.AspNetCore.SignalR.Client;

namespace Turnero.Web.Servicios
{
    /// <summary>
    /// Conexión al Hub de la API para enterarse cuando cambia un turno. Es scoped: en Interactive
    /// Server cada pestaña (circuito) tiene la suya y se cierra cuando termina el circuito.
    /// </summary>
    public sealed class TurnosTiempoReal : IAsyncDisposable
    {
        // Deben coincidir con TurnosHub.Ruta y TurnosHub.EventoTurnosActualizados de la API
        private const string RutaHub = "hubs/turnos";
        private const string EventoTurnosActualizados = "TurnosActualizados";
        private static readonly TimeSpan EsperaEntreIntentos = TimeSpan.FromSeconds(5);

        private readonly HubConnection Conexion;
        private readonly ILogger<TurnosTiempoReal> Logger;
        private readonly CancellationTokenSource Cancelacion = new();
        private Task? Conectando;

        /// <summary>Se dispara cada vez que la API avisa que algún turno cambió.</summary>
        public event Func<Task>? AlCambiar;

        public TurnosTiempoReal(IConfiguration Configuracion, ILogger<TurnosTiempoReal> Logger)
        {
            this.Logger = Logger;

            var UrlBase = new Uri(Configuracion["Api:UrlBase"]!);
            Conexion = new HubConnectionBuilder()
                .WithUrl(new Uri(UrlBase, RutaHub))
                // Si la API se reinicia, la pantalla se reconecta sola sin recargar la página
                .WithAutomaticReconnect(new ReintentoSinLimite(EsperaEntreIntentos))
                .Build();

            Conexion.On(EventoTurnosActualizados, NotificarAsync);
            // Mientras estuvo desconectada pudo perder avisos: al volver se recarga todo
            Conexion.Reconnected += _ => NotificarAsync();
        }

        /// <summary>
        /// Empieza a conectarse sin bloquear la página. WithAutomaticReconnect solo actúa si la
        /// conexión ya se había establecido, así que el primer intento se reintenta aquí: la API
        /// puede no estar lista todavía (ej. ambos proyectos arrancan a la vez desde Visual Studio).
        /// </summary>
        public Task IniciarAsync()
        {
            Conectando ??= ConectarConReintentosAsync(Cancelacion.Token);
            return Task.CompletedTask;
        }

        private async Task ConectarConReintentosAsync(CancellationToken Token)
        {
            for (var Intento = 1; !Token.IsCancellationRequested; Intento++)
            {
                try
                {
                    await Conexion.StartAsync(Token);

                    // Si no conectó a la primera, la pantalla pudo perder cambios mientras esperaba
                    if (Intento > 1)
                        await NotificarAsync();
                    return;
                }
                catch (OperationCanceledException)
                {
                    return;
                }
                catch (Exception Ex)
                {
                    Logger.LogWarning(Ex, "No se pudo conectar al Hub de turnos (intento {Intento}); se reintentará", Intento);
                }

                try
                {
                    await Task.Delay(EsperaEntreIntentos, Token);
                }
                catch (OperationCanceledException)
                {
                    return;
                }
            }
        }

        public bool Conectado => Conexion.State == HubConnectionState.Connected;

        private Task NotificarAsync() => AlCambiar?.Invoke() ?? Task.CompletedTask;

        public async ValueTask DisposeAsync()
        {
            Cancelacion.Cancel();
            if (Conectando is not null)
                await Conectando;

            await Conexion.DisposeAsync();
            Cancelacion.Dispose();
        }
    }
}
