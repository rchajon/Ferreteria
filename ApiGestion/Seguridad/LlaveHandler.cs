using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace ApiGestion.Seguridad
{
    /// <summary>
    /// Solo la aplicación web puede usar la API. Las dos llevan la misma llave en su Web.config
    /// y la web la envía en cada petición.
    /// </summary>
    public class LlaveHandler : DelegatingHandler
    {
        public const string Encabezado = "X-Api-Key";

        private readonly string llave;

        public LlaveHandler(string llave)
        {
            if (string.IsNullOrWhiteSpace(llave))
            {
                throw new ConfigurationErrorsException("Falta LlaveApi en el Web.config de la API.");
            }
            this.llave = llave;
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var valida = request.Headers.TryGetValues(Encabezado, out var valores) && valores.FirstOrDefault() == llave;

            return valida
                ? base.SendAsync(request, cancellationToken)
                : Task.FromResult(request.CreateErrorResponse(HttpStatusCode.Unauthorized, "La llave de la API falta o no es correcta."));
        }
    }
}
