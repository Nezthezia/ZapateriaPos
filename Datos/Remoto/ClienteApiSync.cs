using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;
using Entidades;

namespace Datos.Remoto
{
    public class ClienteApiSync
    {
        private readonly HttpClient _httpClient;

        public ClienteApiSync(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<RespuestaEstadoLicenciaDto> ConsultarEstadoLicenciaAsync(
            Guid cuentaGuid,
            CancellationToken cancellationToken = default)
        {
            var respuesta = await _httpClient.GetFromJsonAsync<RespuestaEstadoLicenciaDto>(
                $"api/suscripcion/{cuentaGuid}",
                cancellationToken);

            return respuesta ?? new RespuestaEstadoLicenciaDto
            {
                CuentaGuid = cuentaGuid,
                EstadoPago = EstadoPago.Inactivo
            };
        }

        public async Task<bool> EnviarLoteAsync(
            PaqueteSyncDto paquete,
            CancellationToken cancellationToken = default)
        {
            using var response = await _httpClient.PostAsJsonAsync(
                "api/sync/lote",
                paquete,
                cancellationToken);

            return response.IsSuccessStatusCode;
        }
    }
}