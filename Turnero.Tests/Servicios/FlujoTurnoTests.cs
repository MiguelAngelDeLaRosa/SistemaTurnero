using Turnero.DTOs;
using Turnero.Enums;
using Turnero.Tests.Infraestructura;

namespace Turnero.Tests.Servicios
{
    /// <summary>
    /// Recorre el ciclo de vida de un turno con TurnoService y EstacionService sobre una BD real
    /// (SQLite en memoria). xUnit crea una instancia por prueba, así que cada una tiene su propia BD.
    /// </summary>
    public sealed class FlujoTurnoTests : IDisposable
    {
        private readonly BaseDatosPrueba BaseDatos = new();

        public void Dispose() => BaseDatos.Dispose();

        [Fact]
        public async Task FlujoBasico_TomarLlamarAtenderCompletar_TerminaCompletadoYLiberaEstacion()
        {
            // 1. Tomar turno
            var Turno = await TomarTurnoAsync();
            Assert.Equal("CAJ-001", Turno.NumeroTurno);
            Assert.Equal(1, Turno.Consecutivo);
            Assert.Equal(TurnoStatus.Esperando, Turno.NumeroEstatus);
            Assert.Equal("Esperando", Turno.Estatus);
            Assert.Equal("Caja", Turno.NombreServicio);

            // 2. Llamar
            using (var Contexto = BaseDatos.CrearContexto())
            {
                var Resultado = await BaseDatos.CrearEstacionService(Contexto).LlamarTurno(Turno.IdTurno);
                Assert.True(Resultado.IsSuccess, Resultado.ErrorMessage);
            }
            var Llamado = await ObtenerTurnoAsync(Turno.IdTurno);
            Assert.Equal(TurnoStatus.Llamando, Llamado.NumeroEstatus);
            Assert.NotNull(Llamado.FechaLlamado);

            // 3. Atender en la estación
            using (var Contexto = BaseDatos.CrearContexto())
            {
                var Resultado = await BaseDatos.CrearEstacionService(Contexto).AtenderTurno(Turno.IdTurno, BaseDatos.IdEstacion);
                Assert.True(Resultado.IsSuccess, Resultado.ErrorMessage);
            }
            var EnServicio = await ObtenerTurnoAsync(Turno.IdTurno);
            Assert.Equal(TurnoStatus.EnServicio, EnServicio.NumeroEstatus);
            Assert.NotNull(EnServicio.FechaEnServicio);
            Assert.Equal(Turno.IdTurno, await BaseDatos.ObtenerTurnoActualDeEstacionAsync());

            // 4. Completar
            using (var Contexto = BaseDatos.CrearContexto())
            {
                var Resultado = await BaseDatos.CrearEstacionService(Contexto).CompletarTurno(Turno.IdTurno);
                Assert.True(Resultado.IsSuccess, Resultado.ErrorMessage);
            }
            var Completado = await ObtenerTurnoAsync(Turno.IdTurno);
            Assert.Equal(TurnoStatus.Completado, Completado.NumeroEstatus);
            Assert.NotNull(Completado.FechaFinalizado);
            Assert.Null(await BaseDatos.ObtenerTurnoActualDeEstacionAsync());
        }

        [Fact]
        public async Task CancelarTurno_TurnoEnEspera_QuedaCancelado()
        {
            var Turno = await TomarTurnoAsync();

            using (var Contexto = BaseDatos.CrearContexto())
            {
                var Resultado = await BaseDatos.CrearEstacionService(Contexto).CancelarTurno(Turno.IdTurno);
                Assert.True(Resultado.IsSuccess, Resultado.ErrorMessage);
            }

            var Cancelado = await ObtenerTurnoAsync(Turno.IdTurno);
            Assert.Equal(TurnoStatus.Cancelado, Cancelado.NumeroEstatus);
            Assert.Equal("Cancelado", Cancelado.Estatus);
            Assert.NotNull(Cancelado.FechaFinalizado);
        }

        private async Task<TurnoDto> TomarTurnoAsync()
        {
            using var Contexto = BaseDatos.CrearContexto();
            var Resultado = await BaseDatos.CrearTurnoService(Contexto)
                .TomarTurno(new TurnoInsertDto { IdTipoServicio = BaseDatos.IdTipoServicio });

            Assert.True(Resultado.IsSuccess, Resultado.ErrorMessage);
            return Resultado.Value!;
        }

        // Se relee con un contexto nuevo para comprobar lo que realmente quedó guardado
        private async Task<TurnoDto> ObtenerTurnoAsync(int IdTurno)
        {
            using var Contexto = BaseDatos.CrearContexto();
            var Resultado = await BaseDatos.CrearTurnoService(Contexto).ObtenerTurnoPorId(IdTurno);

            Assert.True(Resultado.IsSuccess, Resultado.ErrorMessage);
            return Resultado.Value!;
        }
    }
}
