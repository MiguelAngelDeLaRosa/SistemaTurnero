using Microsoft.AspNetCore.SignalR;

namespace Turnero.Hubs
{
    /// <summary>
    /// Canal en tiempo real hacia las pantallas. No tiene métodos porque los clientes solo escuchan:
    /// TurnosController envía "TurnosActualizados" cada vez que un turno cambia.
    /// </summary>
    public class TurnosHub : Hub
    {
        public const string Ruta = "/hubs/turnos";
        public const string EventoTurnosActualizados = "TurnosActualizados";
    }
}
