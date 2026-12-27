using System;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Serilog;

namespace Sistema_de_Gestión_Ferreteria_Juanito.Servicios
{
    /// <summary>Único lugar de la aplicación que habla con la API.</summary>
    public static class ClienteApi
    {
        private static readonly HttpClient cliente = CrearCliente();

        private static HttpClient CrearCliente()
        {
            var nuevo = new HttpClient
            {
                BaseAddress = new Uri(ConfigurationManager.AppSettings["UrlApiGestion"]),
                Timeout = TimeSpan.FromSeconds(30)
            };
            nuevo.DefaultRequestHeaders.Add("X-Api-Key", ConfigurationManager.AppSettings["LlaveApi"]);
            return nuevo;
        }

        /// <summary>Trae un dato, o null si no existe.</summary>
        public static Task<T> Obtener<T>(string ruta) where T : class
        {
            return Pedir<T>(HttpMethod.Get, ruta, null);
        }

        /// <summary>Envía datos y lee la respuesta, o null si la API contesta que no existe.</summary>
        public static Task<T> Consultar<T>(string ruta, object datos) where T : class
        {
            return Pedir<T>(HttpMethod.Post, ruta, datos);
        }

        public static Task<Resultado> Crear(string ruta, object datos)
        {
            return Guardar(HttpMethod.Post, ruta, datos);
        }

        public static Task<Resultado> Actualizar(string ruta, object datos)
        {
            return Guardar(HttpMethod.Put, ruta, datos);
        }

        public static Task<Resultado> Eliminar(string ruta)
        {
            return Guardar(HttpMethod.Delete, ruta, null);
        }

        private static async Task<T> Pedir<T>(HttpMethod metodo, string ruta, object datos) where T : class
        {
            using (var respuesta = await Enviar(metodo, ruta, datos))
            {
                if (respuesta.StatusCode == HttpStatusCode.NotFound)
                {
                    return null;
                }
                respuesta.EnsureSuccessStatusCode();
                return JsonConvert.DeserializeObject<T>(await respuesta.Content.ReadAsStringAsync());
            }
        }

        private static async Task<Resultado> Guardar(HttpMethod metodo, string ruta, object datos)
        {
            try
            {
                using (var respuesta = await Enviar(metodo, ruta, datos))
                {
                    if (respuesta.IsSuccessStatusCode)
                    {
                        return Resultado.Correcto;
                    }

                    var contenido = await respuesta.Content.ReadAsStringAsync();
                    Log.Warning("La API rechazó {Metodo} {Ruta}: {Estado} {Contenido}", metodo, ruta, respuesta.StatusCode, contenido);
                    return new Resultado(LeerMensaje(respuesta.StatusCode, contenido));
                }
            }
            catch (Exception ex) when (ex is HttpRequestException || ex is TaskCanceledException)
            {
                Log.Error(ex, "La API no respondió a {Metodo} {Ruta}", metodo, ruta);
                return new Resultado("No se pudo conectar con el servicio. Intenta de nuevo.");
            }
        }

        private static async Task<HttpResponseMessage> Enviar(HttpMethod metodo, string ruta, object datos)
        {
            using (var peticion = new HttpRequestMessage(metodo, ruta))
            {
                if (datos != null)
                {
                    peticion.Content = new StringContent(JsonConvert.SerializeObject(datos), Encoding.UTF8, "application/json");
                }
                return await cliente.SendAsync(peticion);
            }
        }

        /// <summary>Los rechazos 400 y 409 traen un motivo escrito para la persona; los demás, no.</summary>
        private static string LeerMensaje(HttpStatusCode estado, string contenido)
        {
            if (estado == HttpStatusCode.BadRequest || estado == HttpStatusCode.Conflict)
            {
                var error = JObject.Parse(contenido);
                var campo = error["ModelState"]?.Children<JProperty>().FirstOrDefault()?.Value.FirstOrDefault();
                return (string)(campo ?? error["Message"]);
            }
            return "Ocurrió un error. Intenta de nuevo.";
        }
    }

    public class Resultado
    {
        public static readonly Resultado Correcto = new Resultado(null);

        public Resultado(string error)
        {
            Error = error;
        }

        /// <summary>Qué salió mal, o null si se guardó.</summary>
        public string Error { get; }
    }
}
